using System.Text;
using FCG.Api.Middlewares;
using FCG.Application;
using FCG.Domain.Usuarios;
using FCG.Infrastructure;
using FCG.Infrastructure.Persistencia;
using FCG.Infrastructure.Seguranca;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Logs estruturados: cada log sai em JSON, com os campos ({Metodo}, {StatusCode}...) separados.
builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(opcoes =>
{
    opcoes.IncludeScopes = true;
    opcoes.TimestampFormat = "yyyy-MM-dd HH:mm:ss ";
    opcoes.JsonWriterOptions = new System.Text.Json.JsonWriterOptions { Indented = false };
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opcoes =>
{
    opcoes.SwaggerDoc("v1", new OpenApiInfo { Title = "FIAP Cloud Games", Version = "v1" });

    // O cadeado do Swagger: cole o token do login em "Authorize" e ele vai em todas as requisições.
    var esquema = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Cole aqui o token recebido em POST /api/usuarios/login.",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    opcoes.AddSecurityDefinition("Bearer", esquema);
    opcoes.AddSecurityRequirement(new OpenApiSecurityRequirement { [esquema] = Array.Empty<string>() });
});

builder.Services.AdicionarAplicacao();
builder.Services.AdicionarInfraestrutura(builder.Configuration);

// Sem chave do JWT a API nem sobe: é melhor falhar já na partida do que em cada login.
builder.Services.AddOptions<JwtOptions>()
    .Validate(jwt => Encoding.UTF8.GetByteCount(jwt.Chave ?? string.Empty) >= 32,
        "Configure Jwt:Chave (32+ caracteres) nos User Secrets do projeto FCG.Api.")
    .ValidateOnStart();

// O porteiro: confere a assinatura, o emissor, a audiência e a validade do crachá em cada requisição.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((opcoes, jwt) =>
    {
        // Mantém os nomes das claims como o gerador escreveu ("sub", "role"), sem traduzir.
        opcoes.MapInboundClaims = false;
        opcoes.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Value.Emissor,
            ValidateAudience = true,
            ValidAudience = jwt.Value.Audiencia,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Value.Chave ?? string.Empty)),
            NameClaimType = "name",
            RoleClaimType = "role",
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Primeiro o log (mede tudo), depois o tratamento de erros (embrulha o resto).
app.UseMiddleware<LogDeRequisicoesMiddleware>();
app.UseMiddleware<TratamentoDeErrosMiddleware>();

await PrepararBancoAsync(app);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // Em desenvolvimento a API roda só em HTTP (porta 5000); o redirecionamento fica para produção.
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Aplica as migrations pendentes e cria o primeiro administrador, se necessário.
static async Task PrepararBancoAsync(WebApplication app)
{
    using var escopo = app.Services.CreateScope();
    var servicos = escopo.ServiceProvider;
    var logger = servicos.GetRequiredService<ILogger<Program>>();
    var banco = servicos.GetRequiredService<FcgDbContext>();

    // Nos testes de integração o banco é em memória: sem migrations nem seed.
    if (!banco.Database.IsRelational())
        return;

    if (!banco.Database.GetMigrations().Any())
    {
        logger.LogWarning("Nenhuma migration encontrada. Gere a primeira com: dotnet ef migrations add Inicial");
        return;
    }

    await banco.Database.MigrateAsync();

    await SeedAdministrador.ExecutarAsync(
        banco,
        servicos.GetRequiredService<IHasherDeSenha>(),
        servicos.GetRequiredService<IOptions<AdministradorInicialOptions>>().Value,
        logger);
}

// Necessário para os testes de integração enxergarem a classe Program.
public partial class Program { }
