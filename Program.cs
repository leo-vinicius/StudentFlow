using Application.Interfaces;
using Application.Services;
using Domain.Repositories;
using Infrastructure.Auth;
using Infrastructure.Options;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ── Controllers e OpenAPI ──────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ── JWT ───────────────────────────────────────────────────────────────────
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(JwtOptions.SectionName));

var jwtOptions = builder.Configuration
    .GetSection(JwtOptions.SectionName)
    .Get<JwtOptions>()!;

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// ── Repositórios ──────────────────────────────────────────────────────────
builder.Services.AddSingleton<IAtividadeRepository, InMemoryAtividadeRepository>();
builder.Services.AddSingleton<IUsuarioRepository, InMemoryUsuarioRepository>();

// ── Serviços de domínio / aplicação ───────────────────────────────────────
builder.Services.AddScoped<IAtividadeService, AtividadeService>();
builder.Services.AddScoped<IAnexoService, AnexoService>();
builder.Services.AddScoped<ISubAtividadeService, SubAtividadeService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// ── Serviços de infraestrutura ────────────────────────────────────────────
builder.Services.AddSingleton<IArquivoStorageService, LocalArquivoStorageService>();
builder.Services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();

var app = builder.Build();

// ── Pipeline ──────────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
        options.AddPreferredSecuritySchemes("Bearer"));
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
