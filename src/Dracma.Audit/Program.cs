var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

// Consumer de auditoria será configurado no Dia 6

var app = builder.Build();
app.MapDefaultEndpoints();
app.Run();
