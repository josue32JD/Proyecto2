using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models; 
using Proyecto2Api.Utilidades;
using System.Text;


// Este archivo configura la API para usar JWT como método de autenticación,
// habilita autorización por roles, permite que el frontend haga peticiones con CORS,
// y configura Swagger para probar los endpoints con tokens.
// También define el pipeline de la aplicación: HTTPS, autenticación, autorización y controllers.

var builder = WebApplication.CreateBuilder(args);

// CONFIGURAR AUTENTICACIÓN JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, // Validar emisor del token
            ValidateAudience = true,// Validar audiencia
            ValidateLifetime = true,// Validar que el token no haya expirado
            ValidateIssuerSigningKey = true,// Validar la firma con la clave secreta
            ValidIssuer = builder.Configuration["Jwt:Issuer"], // Emisor válido
            ValidAudience = builder.Configuration["Jwt:Audience"],// Audiencia válida
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])// Clave secreta
            ),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirMVC", policy =>
    {
        policy.WithOrigins(
                "https://localhost:7128", 
                "http://localhost:5000"   
              )
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

builder.Services.AddControllers();

// CONFIGURAR SWAGGER CON JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Agregar definición de seguridad JWT
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa el token JWT en el formato: Bearer {token}"
    });

    // Requerir JWT para todos los endpoints
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

builder.Services.AddSingleton<IntentosLoginHelper>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("PermitirMVC");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();