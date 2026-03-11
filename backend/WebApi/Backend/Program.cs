using Backend.Repositories.Custumer;
using Backend.Repositories.Custumer.Interfaces;
using Backend.Repositories.User;
using Backend.Repositories.User.Interfaces;
using Backend.Services.Authentication;
using Backend.Services.Authentication.Interfaces;
using Backend.Services.Custumer;
using Backend.Services.Custumer.Interfaces;
using Backend.Services.User;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;            // ✅ el que tú SI tienes
using System.Collections.Generic;   // ✅ List<string>
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger + JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Backend API",
        Version = "v1",
        Description = "API Documentation"
    });

    // 🔐 JWT en Swagger (Authorize)
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa el token así: Bearer {tu_token}"
    });

    // ✅ TU CASO: AddSecurityRequirement pide una lambda (Func<OpenApiDocument, OpenApiSecurityRequirement>)
    options.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer", doc),
            new List<string>()
        }
    });
});

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
        )
    };
});

builder.Services.AddAuthorization();

/// Dependency Injection
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ICustumerService, CustumerService>();
builder.Services.AddScoped<CustumerService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<JwtService>();

// User
builder.Services.AddScoped<IUserBAR, UserBAR>();
builder.Services.AddScoped<UserBAR>();
builder.Services.AddScoped<UserService>();

builder.Services.AddScoped<ICustumerBAR, CustumerBAR>();
builder.Services.AddScoped<CustumerBAR>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:4200", 
                "http://localhost:8080", 
                "http://127.0.0.1:8080", 
                "http://192.168.1.100:8080",
                "http://192.168.1.14:4200")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
});


var app = builder.Build();

app.UseCors("AllowAngular");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Backend API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();