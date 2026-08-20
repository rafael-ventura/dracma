var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

// EF Core + MassTransit serão configurados no Dia 2

var app = builder.Build();
app.MapDefaultEndpoints();
app.Run();
