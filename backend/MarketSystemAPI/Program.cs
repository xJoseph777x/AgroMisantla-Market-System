using MarketSystemAPI.Data;
using MarketSystemAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// =======================================
// ========================
// CONEXI�N A SQL SERVER
// No modificar � configurar en appsettings.json local
// ================================================================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// JWT AUTENTICACI�N
// No modificar - compartido por toda la API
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
    });

builder.Services.AddAuthorization();

// ================================================================
// SERVICIOS MOBILE - Joseph
// ================================================================

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ProductoService>();
builder.Services.AddScoped<MensajeService>();


// ================================================================
//FIN SERVICIOS MOBILE
// ================================================================


// ================================================================
// empieza web
// ================================================================
builder.Services.AddScoped<MarketSystemAPI.Services.Web.AuthServiceWeb>();
builder.Services.AddScoped<MarketSystemAPI.Services.Web.DashboardServiceWeb>();
builder.Services.AddScoped<MarketSystemAPI.Services.Web.AgricultoresServiceWeb>();
builder.Services.AddScoped<MarketSystemAPI.Services.Web.PublicacionesServiceWeb>();
builder.Services.AddScoped<MarketSystemAPI.Services.Web.ReportesServiceWeb>();
builder.Services.AddScoped<MarketSystemAPI.Services.Web.CategoriasServiceWeb>();
// ================================================================
// termina web
// ================================================================



// ================================================================
// No modificar
// ================================================================
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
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
        Description = "API para plataforma de comercio agr�cola"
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
// PIPELINE HTTP - No modificar 
// ================================================================
var app = builder.Build();

builder.WebHost.UseUrls("http://localhost:5284", "http://*:5284");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();