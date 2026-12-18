using FCG.Application.Bibliotecas;
using FCG.Application.Jogos;
using FCG.Application.Promocoes;
using FCG.Application.Usuarios;
using Microsoft.Extensions.DependencyInjection;

namespace FCG.Application;

/// <summary>Registra na API os casos de uso da camada Application.</summary>
public static class InjecaoDeDependencia
{
    public static IServiceCollection AdicionarAplicacao(this IServiceCollection services)
    {
        services.AddScoped<CadastrarUsuarioCasoDeUso>();
        services.AddScoped<AutenticarUsuarioCasoDeUso>();
        services.AddScoped<CadastrarJogoCasoDeUso>();
        services.AddScoped<CriarPromocaoCasoDeUso>();
        services.AddScoped<AdquirirJogoCasoDeUso>();
        services.AddScoped<ConsultarCatalogoCasoDeUso>();
        services.AddScoped<ConsultarMinhaBibliotecaCasoDeUso>();
        services.AddScoped<AdministrarUsuariosCasoDeUso>();
        services.AddScoped<ListarUsuariosInativosCasoDeUso>();
        return services;
    }
}
