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
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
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
app.Urls.Clear();
app.Urls.Add("http://localhost:5284");
app.Urls.Add("http://0.0.0.0:5284");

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