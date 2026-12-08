using System.Text;
using HotelApi.Data;
using HotelApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

if (string.Equals(
        Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
        "Development",
        StringComparison.OrdinalIgnoreCase))
{
    var localEnvFile = Path.Combine(Directory.GetCurrentDirectory(), ".env");
    if (File.Exists(localEnvFile))
        DotNetEnv.Env.NoClobber().Load(localEnvFile);
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

var databaseProvider = builder.Configuration["Database:Provider"]
    ?? (builder.Environment.IsProduction() ? "Postgres" : "Sqlite");

switch (databaseProvider.Trim().ToLowerInvariant())
{
    case "postgres":
    case "postgresql":
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required for PostgreSQL.");

        builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        break;
    case "sqlite":
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=hotels.db"));
        break;
    default:
        throw new InvalidOperationException($"Unsupported database provider '{databaseProvider}'.");
}

builder.Services.AddScoped<JwtService>();

var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey))
{
    if (!builder.Environment.IsDevelopment())
        throw new InvalidOperationException("Jwt:Key must be configured outside Development.");

    jwtKey = "HotelsNgSuperSecretDevelopmentKey_ChangeInProd_2026!";
}

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
    throw new InvalidOperationException("Jwt:Key must be at least 32 bytes for HS256.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "HotelApi",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "HotelsNgClient",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    AppDbContext.Seed(db, builder.Configuration, builder.Environment.IsDevelopment());
}

app.MapOpenApi();

app.UseCors();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
