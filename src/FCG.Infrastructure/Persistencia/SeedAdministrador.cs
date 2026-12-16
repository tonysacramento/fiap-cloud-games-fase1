using FCG.Domain.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FCG.Infrastructure.Persistencia;

/// <summary>Dados do primeiro administrador. A senha vem dos User Secrets e nunca vai para o Git.</summary>
public class AdministradorInicialOptions
{
    public const string Secao = "AdministradorInicial";

    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}

/// <summary>
/// Cria o primeiro administrador quando a API inicia, se ainda não existir nenhum.
/// Decisão do grupo: o seed roda na inicialização (e não dentro da migration)
/// para que a senha, lida dos User Secrets, nunca fique gravada no repositório.
/// </summary>
public static class SeedAdministrador
{
    public static async Task ExecutarAsync(
        FcgDbContext banco, IHasherDeSenha hasher, AdministradorInicialOptions opcoes, ILogger logger)
    {
        if (await banco.Usuarios.AnyAsync(u => u.Perfil == Perfil.Administrador))
        {
            logger.LogInformation("Seed do administrador ignorado: já existe um administrador.");
            return;
        }

        if (string.IsNullOrWhiteSpace(opcoes.Senha))
        {
            logger.LogWarning(
                "Seed do administrador ignorado: senha não configurada. Defina {Chave} nos User Secrets.",
                $"{AdministradorInicialOptions.Secao}:Senha");
            return;
        }

        // O admin nasce pelos mesmos métodos do domínio: as regras de e-mail e senha forte valem para ele também.
        var administrador = Usuario.Cadastrar(opcoes.Nome, opcoes.Email, opcoes.Senha, hasher);
        administrador.Promover();

        banco.Usuarios.Add(administrador);
        banco.Bibliotecas.Add(FCG.Domain.Bibliotecas.Biblioteca.Criar(administrador.Id));
        await banco.SaveChangesAsync();

        logger.LogInformation("Primeiro administrador criado: {Email}", opcoes.Email);
    }
}
