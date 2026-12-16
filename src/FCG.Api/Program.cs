using FCG.Application;
using FCG.Domain.Usuarios;
using FCG.Infrastructure;
using FCG.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AdicionarAplicacao();
builder.Services.AdicionarInfraestrutura(builder.Configuration);

var app = builder.Build();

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

app.MapControllers();

app.Run();

// Aplica as migrations pendentes e cria o primeiro administrador, se necessário.
static async Task PrepararBancoAsync(WebApplication app)
{
    using var escopo = app.Services.CreateScope();
    var servicos = escopo.ServiceProvider;
    var logger = servicos.GetRequiredService<ILogger<Program>>();
    var banco = servicos.GetRequiredService<FcgDbContext>();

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
