using ASPNETCoreChatGPT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ASPNETCoreChatGPT.Controllers
{
    [ApiController]
    [Route("api/[action]")]
    public class ChatGPTController : Controller
    {
        private readonly ApiKeys _apiKeys;

        public ChatGPTController(IOptions<ApiKeys> apiKeys)
        {
            _apiKeys = apiKeys.Value;
        }

        [HttpPost]
        public async Task<IActionResult> AskChatGPT([FromBody] dynamic? query)
        {
            string chatURL = _apiKeys.Chatendpoint;
            string apiKey = _apiKeys.gptoss;
            StringBuilder sb = new StringBuilder();

            HttpClient oClient = new HttpClient();
            oClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            ChatRequest oRequest = new ChatRequest();
            oRequest.model = "openai/gpt-oss-20b";
            //oRequest.model = "meta-llama/llama-4-scout-17b-16e-instruct";


            string jsonString = query.GetRawText();
            var messages = JsonConvert.DeserializeObject<Message[]>(jsonString);

            List<Message> messageList = new List<Message>();

            foreach (var m in messages)
            {
                Message oMessage = new Message();
                oMessage.role = m.role;
                oMessage.content = m.content;

                messageList.Add(oMessage);
            }

            oRequest.messages = messageList.ToArray();

            string oReqJSON = JsonConvert.SerializeObject(oRequest);
            HttpContent oContent = new StringContent(oReqJSON, Encoding.UTF8, "application/json");

            HttpResponseMessage oResponseMessage = await oClient.PostAsync(chatURL, oContent);

            if (oResponseMessage.IsSuccessStatusCode)
            {
                string oResJSON = await oResponseMessage.Content.ReadAsStringAsync();

                ChatResponse oResponse = JsonConvert.DeserializeObject<ChatResponse>(oResJSON);

                foreach (Choice c in oResponse.choices)
                {
                    sb.Append(c.message.content);
                }

                HttpChatGPTResponse oHttpResponse = new HttpChatGPTResponse()
                {
                    Success = true,
                    Data = sb.ToString()
                };

                return Ok(oHttpResponse);
            }
            else
            {
                string oFailReason = await oResponseMessage.Content.ReadAsStringAsync();
                return BadRequest(oFailReason); ;
            }
        }

        /// <summary>
        ///Generates an image based on the specified prompt and returns it as a base64-encoded PNG string.
        /// </summary>
        /// <remarks>This method sends a POST request to an external image generation API using the
        /// provided prompt. The prompt must be supplied in the request body. If the API request fails, an error message
        /// is returned in the response.</remarks>
        /// <param name="data">The prompt data containing the text description used to generate the image. Cannot be null or empty.</param>
        /// <returns>An IActionResult containing the generated image in base64 format if successful; otherwise, a BadRequest
        /// result with an error message.</returns>
        [HttpPost]
        public async Task<IActionResult> GenerateImage([FromBody] PromptData data)
        {
            string endpoint = _apiKeys.Imagendpoint2;
            string apiKey = _apiKeys.stabilityAI;

            if (data == null || string.IsNullOrWhiteSpace(data.Prompt))
                return BadRequest("Prompt cannot be empty.");

            using var client = new HttpClient();

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

            client.DefaultRequestHeaders.Accept.ParseAdd("image/*");

            try
            {
                var form = new MultipartFormDataContent();

                var prompt = new StringContent(data.Prompt);
                prompt.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("form-data")
                {
                    Name = "\"prompt\""
                };

                var aspect = new StringContent("1:1");
                aspect.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("form-data")
                {
                    Name = "\"aspect_ratio\""
                };

                var format = new StringContent("png");
                format.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("form-data")
                {
                    Name = "\"output_format\""
                };

                form.Add(prompt);
                form.Add(aspect);
                form.Add(format);


                var response = await client.PostAsync(endpoint, form);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return BadRequest(error);
                }

                var imageBytes = await response.Content.ReadAsByteArrayAsync();
                var base64 = Convert.ToBase64String(imageBytes);

                return Ok(new
                {
                    success = true,
                    image = $"data:image/png;base64,{base64}"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
