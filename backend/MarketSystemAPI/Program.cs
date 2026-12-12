using MarketSystemAPI.Data;
using MarketSystemAPI.Hubs;
using MarketSystemAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ================================================================
// CONEXIÓN A SQL SERVER
// ================================================================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// ================================================================
// JWT AUTENTICACIÓN
// ================================================================
var jwtKey = builder.Configuration["Jwt:Key"]!;
var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
var jwtAudience = builder.Configuration["Jwt:Audience"]!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey))
        };

        // Configurar SignalR para recibir token en query string
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;

                // Buscar token en query string para SignalR
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hub/mensajes"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// ================================================================
// SERVICIOS
// ================================================================
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ProductoService>();
builder.Services.AddScoped<MensajeService>();
builder.Services.AddSignalR();

// Servicios Web
builder.Services.AddScoped<MarketSystemAPI.Services.Web.AuthServiceWeb>();
builder.Services.AddScoped<MarketSystemAPI.Services.Web.DashboardServiceWeb>();
builder.Services.AddScoped<MarketSystemAPI.Services.Web.AgricultoresServiceWeb>();
builder.Services.AddScoped<MarketSystemAPI.Services.Web.PublicacionesServiceWeb>();
builder.Services.AddScoped<MarketSystemAPI.Services.Web.ReportesServiceWeb>();
builder.Services.AddScoped<MarketSystemAPI.Services.Web.CategoriasServiceWeb>();
builder.Services.AddScoped<AzureStorageService>();

// ================================================================
// CORS
// ================================================================
// Orígenes extra se configuran en "Cors:AllowedOrigins" (en Azure: Cors__AllowedOrigins__0, __1, ...)
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
var esDesarrollo = builder.Environment.IsDevelopment();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.SetIsOriginAllowed(origin =>
              {
                  if (allowedOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase))
                      return true;

                  if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri))
                      return false;

                  // Static Web App del proyecto (incluye entornos de preview)
                  if (uri.Scheme == Uri.UriSchemeHttps
                      && uri.Host.StartsWith("purple-glacier-0a94e500f", StringComparison.OrdinalIgnoreCase)
                      && uri.Host.EndsWith(".azurestaticapps.net", StringComparison.OrdinalIgnoreCase))
                      return true;

                  // localhost solo en desarrollo
                  return esDesarrollo && uri.Host == "localhost";
              })
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Market System API",
        Version = "v1",
        Description = "API para plataforma de comercio agrícola"
    });

    options.AddSecurityDefinition("Bearer", new()
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Ingresa el token JWT"
    });

    options.AddSecurityRequirement(new()
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ================================================================
// PIPELINE HTTP
// ================================================================
var app = builder.Build();

// Configurar puertos
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Urls.Clear();
app.Urls.Add($"http://0.0.0.0:{port}");

// Swagger solo en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

// Mapear Hub ANTES de MapControllers
app.MapHub<MensajeHub>("/hub/mensajes");
app.MapControllers();

app.Run();
app.Run();