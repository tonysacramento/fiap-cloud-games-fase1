using System.Security.Claims;
using FCG.Domain.Usuarios;

namespace FCG.Api.Seguranca;

/// <summary>Nomes dos perfis usados no [Authorize(Roles = ...)], iguais aos do token ("role").</summary>
public static class Perfis
{
    public const string Administrador = nameof(Perfil.Administrador);
}

public static class ClaimsPrincipalExtensoes
{
    /// <summary>
    /// "Quem sou eu?": o Id do usuário vem de dentro do crachá (claim "sub"), assinado pelo servidor.
    /// Nunca do corpo da requisição, senão daria para agir em nome de outra pessoa.
    /// </summary>
    public static Guid ObterUsuarioId(this ClaimsPrincipal usuario) =>
        Guid.Parse(usuario.FindFirstValue("sub")
            ?? throw new InvalidOperationException("Token sem a claim 'sub'."));
}
