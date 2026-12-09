# Project instructions

Teaching sample for an AI engineering workshop: a customer order agent with a
.NET 10 backend and an Angular 21 chat UI. All source lives under `src/`.

## Layout

- `src/AgentWorkshop/` — .NET 10 solution (`AgentWorkshop.slnx`).
  - `src/AgentWorkshop/AgentWorkshop/Program.cs` — endpoints and DI.
  - `src/AgentWorkshop/AgentWorkshop/Agents/OrderAgentFactory.cs` — builds the `AIAgent` and registers tools.
  - `src/AgentWorkshop/AgentWorkshop/Tools/OrderTools.cs` — tool methods exposed to the model.
  - `src/AgentWorkshop/AgentWorkshop/Data/InMemoryStore.cs` — seeded products/orders; all access under `lock (_sync)`.
  - `src/AgentWorkshop/AgentWorkshop/Sessions/` — per-session `AgentSession` store with a `SemaphoreSlim` gate.
  - `src/AgentWorkshop/AgentWorkshop/Configuration/AISettings.cs` — strongly typed `AI` config section.
- `src/order-agent-chat-ui/` — Angular standalone app with signals and Tailwind CSS v4.
  - `src/order-agent-chat-ui/src/app/chat/` — chat screen.
  - `src/order-agent-chat-ui/src/app/services/chat.service.ts` — `POST /api/chat`.
  - `src/order-agent-chat-ui/proxy.conf.json` — forwards `/api` to `http://localhost:5000`.

## Commands

Backend (from `src/AgentWorkshop/`):

```bash
dotnet build
dotnet run --project AgentWorkshop --urls http://localhost:5000
```

Frontend (from `src/order-agent-chat-ui/`):

```bash
npm install
npm start        # dev server on http://localhost:4200 with proxy
npm run build
```

## Configuration and secrets

- `AI.ApiKey` must never be committed. The real value belongs in
  `src/AgentWorkshop/AgentWorkshop/appsettings.Development.json`, which is git-ignored,
  or in the `AI__ApiKey` environment variable / .NET user secrets.
- `appsettings.json` must keep `AI.ApiKey` empty. Use
  `appsettings.Development.example.json` as the template.
- Other AI settings (`Endpoint`, `ChatModel`, `Instructions`) live in
  `appsettings.json`.

## Conventions

- Keep the API contract `{ sessionId, reply }` in sync between
  `src/AgentWorkshop/AgentWorkshop/Models/ChatResponse.cs` and the `ChatResponse`
  interface in `chat.service.ts`.
- Add new model capabilities as methods on `OrderTools` and register them in
  `OrderAgentFactory` with `AIFunctionFactory.Create`.
- Keep the in-memory store thread-safe; do not read `_products`/`_orders`
  outside the lock.
- Angular components are standalone, use `ChangeDetectionStrategy.OnPush`, and
  keep the UI Persian/RTL.
- Do not edit `bin/`, `obj/`, `node_modules/`, `dist/`, or `.angular/`.

## Verification

- `dotnet build` must pass.
- `npm run build` must pass.
- For behavior changes, start both apps and exercise `POST /api/chat` through the
  Angular proxy on port 4200.
