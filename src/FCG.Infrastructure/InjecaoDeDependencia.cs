using FCG.Domain.Usuarios;
using FCG.Infrastructure.Persistencia;
using FCG.Infrastructure.Seguranca;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FCG.Infrastructure;

/// <summary>Registra na API tudo o que a camada de infraestrutura oferece.</summary>
public static class InjecaoDeDependencia
{
    public static IServiceCollection AdicionarInfraestrutura(this IServiceCollection services, IConfiguration configuration)
    {
        // A string de conexão (com a senha do banco) vem dos User Secrets.
        var conexao = configuration.GetConnectionString("FcgDatabase");

        services.AddDbContext<FcgDbContext>(opcoes => opcoes.UseSqlServer(conexao));
        services.AddSingleton<IHasherDeSenha, HasherDeSenhaPbkdf2>();
        services.Configure<AdministradorInicialOptions>(
            configuration.GetSection(AdministradorInicialOptions.Secao));

        return services;
    }
}
