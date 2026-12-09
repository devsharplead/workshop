# Customer Order Agent — AI Engineering Workshop

A small, end-to-end teaching sample that shows how to connect an LLM agent to a
real API and a real UI.

- **Backend:** .NET 10 Minimal API using `Microsoft.Agents.AI` and the OpenAI SDK
- **Frontend:** Angular 21 (standalone components, signals) with Tailwind CSS v4
- **Agent:** A customer-order assistant with function tools over an in-memory store
- **UI:** Persian, right-to-left chat interface

> Everything is a demo. Products, prices, orders, and sessions are fictional and
> stored in memory. Restarting the API resets all data.

## Project structure

```text
.
├── AGENTS.md                      # OpenCode project instructions
├── opencode.jsonc                 # OpenCode permissions and watcher config
├── .gitignore
├── .gitattributes
└── src/
    ├── AgentWorkshop/             # .NET 10 solution
    │   ├── AgentWorkshop.slnx
    │   └── AgentWorkshop/
    │       ├── Program.cs         # Endpoints and dependency injection
    │       ├── Agents/            # Agent factory (model + tools)
    │       ├── Tools/             # Functions exposed to the model
    │       ├── Data/              # Seeded in-memory products and orders
    │       ├── Sessions/          # Per-conversation agent sessions
    │       ├── Models/            # API request/response records
    │       └── Configuration/     # Strongly typed AI settings
    └── order-agent-chat-ui/       # Angular 21 chat UI
        ├── proxy.conf.json        # /api -> http://localhost:5000
        └── src/app/
            ├── chat/              # Chat screen
            └── services/          # ChatService
```

## How it works

```text
Browser (Angular, port 4200)
        │  POST /api/chat
        ▼
Angular dev-server proxy
        │
        ▼
.NET Minimal API (port 5000)
        │
        ├── InMemorySessionStore ── one AgentSession per conversation
        │
        ▼
AIAgent (Microsoft.Agents.AI + OpenAI)
        │
        ├── tool call: SearchProducts
        ├── tool call: GetAllProducts
        ├── tool call: GetOrderStatus
        ├── tool call: GetAllOrders
        └── tool call: CreateDemoOrder
        │
        ▼
InMemoryStore (thread-safe, resets on restart)
```

The model decides when to call a tool. `OrderTools` is a thin wrapper around
`InMemoryStore`, and every tool is registered with `AIFunctionFactory.Create` in
`OrderAgentFactory`.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Node.js 20.19+, 22.12+, or 24
- npm
- An OpenAI-compatible API endpoint and key

## Setup

### 1. Configure the backend

The API key is not committed. Create your local settings file from the template:

```bash
cd src/AgentWorkshop/AgentWorkshop
cp appsettings.Development.example.json appsettings.Development.json
```

Then set `AI.ApiKey` in `appsettings.Development.json`:

```json
{
  "AI": {
    "ApiKey": "sk-your-api-key-here"
  }
}
```

You can also use an environment variable instead:

```bash
# PowerShell
$env:AI__ApiKey="sk-your-api-key-here"

# Bash
export AI__ApiKey="sk-your-api-key-here"
```

`appsettings.json` contains the non-secret settings:

| Setting | Description |
| --- | --- |
| `AI.Endpoint` | OpenAI-compatible base URL |
| `AI.ChatModel` | Model name sent to the endpoint |
| `AI.Instructions` | System prompt for the agent |
| `AI.AudioModel` | Reserved for a future audio feature |

The API refuses to start if `AI.ApiKey` is empty.

### 2. Run the backend

```bash
cd src/AgentWorkshop
dotnet run --urls http://localhost:5000
```

Verify it is running:

```bash
curl http://localhost:5000/
```

### 3. Run the frontend

In a second terminal:

```bash
cd src/order-agent-chat-ui
npm install
npm start
```

Open <http://localhost:4200>. The dev server proxies `/api` to
`http://localhost:5000`, so CORS is not needed in development.

If your API runs on another port, update `target` in
`src/order-agent-chat-ui/proxy.conf.json`.

## API

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/` | Health/status response |
| `GET` | `/api/products` | All seeded products |
| `GET` | `/api/orders` | All seeded demo orders |
| `POST` | `/api/chat` | Send a message to the agent |
| `DELETE` | `/api/sessions/{sessionId}` | Remove a conversation session |

### Chat request

```json
{
  "sessionId": "optional-session-id",
  "message": "Which laptops do you have?"
}
```

### Chat response

```json
{
  "sessionId": "server-session-id",
  "reply": "We have two laptops available..."
}
```

Omit `sessionId` to start a new conversation. Send the returned `sessionId` on
later requests to keep the conversation context.

## Demo data

Four products are seeded in `InMemoryStore`:

| ID | Product | Category | Price (Toman) | Stock |
| --- | --- | --- | --- | --- |
| 1 | Lenovo ThinkPad E16 | Laptop | 65,000,000 | 10 |
| 2 | Dell Inspiron 15 | Laptop | 48,000,000 | 8 |
| 3 | Logitech MX Master 3S | Accessories | 6,500,000 | 15 |
| 4 | Apple AirPods Pro | Accessories | 12,000,000 | 5 |

Two demo orders (`1001` and `1002`) are also seeded. `CreateDemoOrder` creates
new orders and reduces stock, but only in memory.

## Build

```bash
# Backend
cd src/AgentWorkshop
dotnet build

# Frontend
cd src/order-agent-chat-ui
npm run build
```

Frontend output is written to `src/order-agent-chat-ui/dist/`.

## Teaching notes

- **Sessions are in memory.** They disappear when the API restarts and are never
  evicted, so a long-running demo grows without bound.
- **No authentication or authorization.** The delete-session endpoint accepts any
  session ID. This is intentional for a workshop, not for production.
- **The model is not trusted with data.** It can only see what the tools return.
  Keep business rules inside tools, not in the system prompt.
- **Tool descriptions matter.** The `[Description]` attributes on `OrderTools`
  are part of the prompt and directly affect tool selection.
- **Secrets stay out of git.** `appsettings.Development.json`, `.env` files, and
  keys are git-ignored; commit `appsettings.Development.example.json` instead.

## Troubleshooting

| Symptom | Fix |
| --- | --- |
| `AI API Key is missing.` | Set `AI.ApiKey` in `appsettings.Development.json` or `AI__ApiKey` |
| UI shows “ارتباط با سرور برقرار نشد” | Start the API on port 5000, or update `proxy.conf.json` |
| `404` from `/api/chat` | Check the proxy target and that the API is running |
| Frontend build fails on Node version | Use Node 20.19+, 22.12+, or 24 |
| Orders/products reset unexpectedly | Expected: the store is in memory |

## License

This sample is provided for educational use.
