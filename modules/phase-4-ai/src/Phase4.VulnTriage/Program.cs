using Microsoft.Extensions.AI;
using OpenAI.Chat;
using Phase4.VulnTriage.Controllers;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

// Key in user-secrets: dotnet user-secrets set "OpenAI:ApiKey" "sk-..."
var apiKey = builder.Configuration["OpenAI:ApiKey"] ?? "missing-key";
builder.Services.AddChatClient(new ChatClient(builder.Configuration["OpenAI:Model"] ?? "gpt-4.1-mini", apiKey).AsIChatClient());

// Everything below lives in TriageController.cs. Singletons, because they hold the in-memory state.
builder.Services.AddSingleton<FakeJiraClient>();
builder.Services.AddSingleton<IJiraClient>(sp => sp.GetRequiredService<FakeJiraClient>());
builder.Services.AddSingleton<TriageRunner>();
builder.Services.AddHostedService<DailyTriageJob>();   // 02:00 UTC every day

var app = builder.Build();
app.MapControllers();
app.Run();
