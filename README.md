# ASP.NET Core AI Chatbot (Swagger API + Web UI)

This is a simple **ASP.NET Core MVC** chatbot demo that includes:

- **Swagger** to test the chat/image endpoints
- A **web chat UI** at `/Home/Index`
- Configuration via `appsettings.json` (`ApiKeys` section)

## Project structure

- **Solution**: `ASPNETCoreChatGPT.sln`
- **Web app**: `ASPNETCoreChatGPT/`
  - Controllers: `ASPNETCoreChatGPT/Controllers/`
  - UI: `ASPNETCoreChatGPT/Views/Home/Index.cshtml`
  - Static assets: `ASPNETCoreChatGPT/wwwroot/`

## Prerequisites

- **.NET SDK**: .NET 7+ (recommended .NET 8)

## Configure API keys (required)

Update `ASPNETCoreChatGPT/appsettings.json`:

- **ApiKeys:Chatendpoint**: chat/completions endpoint used by `ChatGPTController.AskChatGPT`
- **ApiKeys:gptoss**: bearer token for that endpoint
- **ApiKeys:Imagendpoint2**: image generation endpoint used by `ChatGPTController.GenerateImage`
- **ApiKeys:stabilityAI**: bearer token for that image endpoint

> Tip: Don’t commit real secrets. For local development, you can keep secrets in `appsettings.Development.json` (not currently populated in this repo) or use User Secrets.

## Run locally

### Option A: Visual Studio

1. Open `ASPNETCoreChatGPT.sln`
2. Set the startup project to `ASPNETCoreChatGPT`
3. Run (F5)

### Option B: CLI

From the repo root:

```bash
dotnet restore
dotnet run --project ASPNETCoreChatGPT/ASPNETCoreChatGPT.csproj
```

## URLs

By default, the project runs on:

- **Swagger**: `http://localhost:5064/swagger/index.html`
- **Web UI**: `http://localhost:5064/Home/Index`

The default port is set in `ASPNETCoreChatGPT/Properties/launchSettings.json` (`applicationUrl`).

## Screenshots (UI demo)

Screenshots are stored under `docs/images/`.

### Chat UI (light mode)

![Chat UI (light mode)](docs/images/chat-ui-light.png)

### Chat UI (dark mode)

![Chat UI (dark mode)](docs/images/chat-ui-dark.png)

### Image generation

![Image generation](docs/images/image-gen.png)

### Image preview (modal)

![Image preview modal](docs/images/image-preview-modal.png)

## Notes / Troubleshooting

- **401/403 from chat endpoint**: verify `ApiKeys:gptoss` and `ApiKeys:Chatendpoint`
- **Image generation errors**: verify `ApiKeys:stabilityAI` and `ApiKeys:Imagendpoint2`
- **Port already in use**: change `applicationUrl` in `ASPNETCoreChatGPT/Properties/launchSettings.json`
