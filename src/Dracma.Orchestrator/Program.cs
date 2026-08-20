var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

// Saga state machine será configurada no Dia 4

var app = builder.Build();
app.MapDefaultEndpoints();
app.Run();
