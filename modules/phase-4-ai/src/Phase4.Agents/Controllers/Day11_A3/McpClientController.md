# McpClientController: tools over MCP (server + client)

**Code:**
- [McpOrderTools.cs](../../Mcp/McpOrderTools.cs): the **server**: the order tools exposed at `POST /mcp`.
- [Program.cs](../../Program.cs): `AddMcpServer().WithHttpTransport(Stateless).WithTools<McpOrderTools>()` + `MapMcp("/mcp")`.
- [McpClientController.cs](McpClientController.cs): the **client**: discovers the tools and gives them to the agent.

**Endpoints:**
- `GET /mcp-client/tools` (header `X-User-Id`) → what the server offers (`tools/list`): name, description, JSON schema.
- `POST /mcp-client/chat` (header `X-User-Id`) `{ message }` → `{ answer, stopReason, toolsFromServer, steps }`

**In one line:** MCP is a standard way to offer tools, so any agent (VS Code, Claude Desktop, ours) can use them with **config only**, no integration code per tool.

## What we create vs. what we expose

```
WE CREATE (our app)                                  WE EXPOSE
─────────────────────────────────                    ─────────────────────────
SupportTools (C#)                                    POST /mcp
  GetOrder, ListMyOrders, RefundOrder                   tools/list → names + descriptions + schemas
  + rules: owner check, 50 USD approval,                tools/call → runs ONE tool, returns its text
    idempotency
McpOrderTools → wraps SupportTools                   (no model, no agent loop, no /chat)
Program.cs → AddMcpServer + MapMcp("/mcp")


CLIENT (VS Code, Claude Desktop, another team, or our McpClientController)
──────────────────────────────────────────────────────────────────────────
1. connect to /mcp → tools/list            → gets 3 tools
2. user message + those tools → ITS model  → "call GetOrder(123)"
3. tools/call GetOrder(123) → our /mcp     → our C# runs → "order 123: shoes, delivered"
4. result → ITS model                      → answer (or another tools/call)
```

We provide the **tools**; the client provides the **model and the loop**. The client never calls our chat endpoint or our model.

## Why MCP: external API vs. MCP

| | Calling an external REST API from your agent | Using an MCP server |
|---|---|---|
| Your work | write a tool **per endpoint**: C# method, description, parameters, HTTP client, auth, parsing | add the **URL** to config |
| Discovering tools | you read their docs | `tools/list` returns names, descriptions and schemas |
| New tool added by the provider | you write more code | it appears on the next `tools/list` |
| What the client calls | URLs and verbs | a **named tool with arguments**: `tools/call GetOrder(orderId: 123)` |

- The client calls a **tool**, not a REST endpoint. Under the hood it's an HTTP POST to `/mcp`; inside the server the tool can query a DB or call other REST APIs, and the client never sees that.
- MCP doesn't remove the tool code. The **provider writes it once**, instead of every client writing it again.
- **Written once per side:**
  - The client implements the MCP protocol once (connect, `tools/list`, `tools/call`), usually through an SDK (`ModelContextProtocol` in .NET) or built into the app (VS Code, Claude Desktop).
  - After that, every new server is just another URL: get its tools, let the model pick, call them.
  - Any client works with any server, like USB.

## One app, two doors

```
Container app  (https://support-api.example.com)
├── POST /support/chat   REST: our agent (our model + loop + tools) for our UI
└── POST /mcp            MCP: only the tools, for external clients (their model + loop)
            └── both → SupportTools → OrderStore   (same rules either way)
```

**MCP is not REST:** it uses HTTP for transport and **JSON-RPC** for the format.
- **REST:** a URL per resource and the verb says what to do (`GET /orders/123`).
- **MCP:** **one URL**, and the method is in the body:

```
POST /mcp  { "method": "initialize" }
POST /mcp  { "method": "tools/list" }
POST /mcp  { "method": "tools/call", "params": { "name": "GetOrder", "arguments": { "orderId": "123" } } }
```

**A client's config is just the URL** (VS Code example):

```json
{ "servers": { "orders": { "type": "http", "url": "https://support-api.example.com/mcp" } } }
```

`/mcp-client/*` in this repo is only a **demo client**; it's not part of what you expose.

## Auth: same as an SPA calling an API (OAuth 2.1)

```
1. Client → POST /mcp (no token)
   Server → 401 + WWW-Authenticate: points to /.well-known/oauth-protected-resource
2. Client reads that metadata → "my auth server is https://login.example.com"
3. User logs in in the browser (OAuth + PKCE) → client gets an access token
4. Every request:  POST /mcp   Authorization: Bearer <token>   { initialize | tools/list | tools/call }
```

- **Authentication, the server's job:** validate the token on **every** request (signature, expiry, audience = this MCP server), then take the user id from its claims.
- **Authorization, per tool call:**
  - Scopes: `orders:read` allows `GetOrder` and `ListMyOrders`; `orders:refund` is also needed for `RefundOrder`.
  - Rules in the tools: the owner check and the 50 USD approval tier.
  - The user comes from the **token**, never from a tool argument.

```csharp
builder.Services.AddAuthentication().AddJwtBearer(...);   // validate tokens from your identity provider
app.MapMcp("/mcp").RequireAuthorization();                // no valid token → 401
var userId = http.HttpContext!.User.FindFirst("sub")!.Value;   // in McpOrderTools, instead of X-User-Id
```

**Interview points:**
- **No token passthrough:** don't forward the client's token to other APIs; get a separate token for them (on-behalf-of).
- **Local stdio servers** don't use OAuth; they usually read an API key from environment variables.
- The demo's `X-User-Id` header can be faked by anyone.

## The two sides

```
MCP client (McpClientController)                 MCP server (McpOrderTools at /mcp)
  no SupportTools, no OrderStore                   GetOrder, ListMyOrders (ReadOnly)
  only: URL + the user's identity                  RefundOrder (Destructive, Idempotent)
                                                   → delegates to SupportTools: same rules
  initialize  ───────────────────────────────►    agree on capabilities
  tools/list  ───────────────────────────────►    3 tools + JSON schemas
  model asks for GetOrder(123)
  tools/call  ───────────────────────────────►    runs the real C#, returns text
```

## The flow (chat)

1. `ConnectAsync`: `HttpClientTransport(url, header X-User-Id)` → `McpClient.CreateAsync` (sends `initialize`).
2. `ListToolsAsync()`: each `McpClientTool` **is** an `AIFunction`, so it goes straight into the tool list.
3. The same `AgentLoop` as day 9. When the model calls a tool, the client sends `tools/call`; the server runs it.

## Key ideas

1. **Tools as a service:** write the tools once; every MCP client gets them. Swap the URL → a different server, same client code.
2. **Rules stay in the server:** the 50 USD approval tier, owner check and idempotency run there, whatever the client does.
3. **Identity from the request, never from a tool argument,** so a model can't choose whose orders it touches. Real app: OAuth token, `RequireAuthorization()`.
4. **Hints:** `ReadOnly`, `Destructive`, `Idempotent` let clients like VS Code ask the user before a refund. Hints, not security.
5. **Stateless transport:** no server session, so any instance behind a load balancer can answer.

**Interview line:**
> "I exposed the order tools as an MCP server, delegating to the same tool code, so the owner check, approval tier and idempotency live in the server. Any MCP client discovers them with tools/list and calls them with tools/call; our own agent is just one client. Identity comes from the caller's token, never from tool arguments."

**Known gaps:**
- `X-User-Id` is a header anyone can set. Real app: OAuth, and the user from the token's claims.
- A new client and `initialize` round trip per request. Fix: reuse a client per user/session, or cache the tool list.
- MCP idempotency key is `mcp:{userId}` for all calls: two genuine 30 USD refunds on one order look like the same request. Fix: the client sends a key per request.

## Test cases

- `GET /mcp-client/tools`: 3 tools, `RefundOrder` marked destructive.
- No `X-User-Id`: the server returns an MCP error, "Not signed in".
- Alice asks for Bob's order through MCP: "order not found", same as day 9.
- Refund 80 via MCP: pending approval, not refunded.

## Quick check

1. Where do the refund rules live, and why there?
2. Why must the user come from the request, not a tool argument?
3. MCP vs. just calling a REST API from a tool: what does MCP add?
