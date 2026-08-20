using System.Text;
using Dracma.Gateway.Data;
using Dracma.Shared;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddDbContext<GatewayDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("authdb")));

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key not configured");
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey         = signingKey,
            ValidateIssuer           = false,
            ValidateAudience         = false,
            ClockSkew                = TimeSpan.Zero,
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddSignalR();

// YARP reverse proxy
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.AddServiceDefaults();

// Migrate + seed on startup in dev
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<GatewayDbContext>();
    await db.Database.MigrateAsync();
    await SeedAsync(db);
}

// Correlation id middleware
app.Use(async (ctx, next) =>
{
    if (!ctx.Request.Headers.ContainsKey(CorrelationHeaders.HeaderName))
        ctx.Request.Headers[CorrelationHeaders.HeaderName] = Guid.NewGuid().ToString();
    ctx.Response.Headers[CorrelationHeaders.HeaderName] =
        ctx.Request.Headers[CorrelationHeaders.HeaderName];
    await next();
});

app.UseAuthentication();
app.UseAuthorization();

// Auth endpoints
app.MapPost("/auth/login", async (LoginRequest req, GatewayDbContext db) =>
{
    var player = await db.Players.FirstOrDefaultAsync(p => p.Username == req.Username);
    if (player is null) return Results.Unauthorized();

    var hasher = new PasswordHasher<Player>();
    var result = hasher.VerifyHashedPassword(player, player.PasswordHash, req.Password);
    if (result == PasswordVerificationResult.Failed) return Results.Unauthorized();

    var claims = new[]
    {
        new Claim(JwtRegisteredClaimNames.Sub,  player.Id.ToString()),
        new Claim(JwtRegisteredClaimNames.Name, player.DisplayName),
        new Claim("role", player.Role),
        new Claim("acc",  player.AccountId.ToString()),
    };

    var token = new JwtSecurityToken(
        claims:   claims,
        expires:  DateTime.UtcNow.AddMinutes(15),
        signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));

    return Results.Ok(new
    {
        token      = new JwtSecurityTokenHandler().WriteToken(token),
        expiresIn  = 900,
        player = new { player.Id, player.DisplayName, player.Role, player.AccountId }
    });
});

app.MapDefaultEndpoints();
app.MapReverseProxy();

app.Run();

static async Task SeedAsync(GatewayDbContext db)
{
    if (await db.Players.AnyAsync()) return;

    var hasher = new PasswordHasher<Player>();

    var rafa = new Player
    {
        Id          = Guid.Parse("11111111-0000-0000-0000-000000000001"),
        Username    = "rafa",
        DisplayName = "Rafa o Bravo",
        Role        = "player",
        AccountId   = Guid.Parse("aaaa0000-0000-0000-0000-000000000001"),
    };
    rafa.PasswordHash = hasher.HashPassword(rafa, "senha123");

    var gm = new Player
    {
        Id          = Guid.Parse("11111111-0000-0000-0000-000000000002"),
        Username    = "taverna",
        DisplayName = "O Taverneiro",
        Role        = "gamemaster",
        AccountId   = Guid.Parse("aaaa0000-0000-0000-0000-000000000002"),
    };
    gm.PasswordHash = hasher.HashPassword(gm, "mestre123");

    db.Players.AddRange(rafa, gm);
    await db.SaveChangesAsync();
}

record LoginRequest(string Username, string Password);
