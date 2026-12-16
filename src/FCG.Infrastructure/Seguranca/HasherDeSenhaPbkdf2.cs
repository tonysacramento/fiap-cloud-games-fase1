using FCG.Domain.Usuarios;
using Microsoft.AspNetCore.Identity;

namespace FCG.Infrastructure.Seguranca;

/// <summary>
/// Implementação de IHasherDeSenha com PBKDF2 (decisão do grupo).
/// Usa o PasswordHasher da Microsoft: hash lento de propósito e com salt aleatório,
/// então duas pessoas com a mesma senha ficam com hashes diferentes.
/// </summary>
public class HasherDeSenhaPbkdf2 : IHasherDeSenha
{
    // O PasswordHasher pede um "usuário" genérico, mas não usa esse valor no cálculo.
    private static readonly object UsuarioGenerico = new();
    private readonly PasswordHasher<object> _hasher = new();

    public string GerarHash(string senha) =>
        _hasher.HashPassword(UsuarioGenerico, senha);

    public bool Conferir(string senha, string hash) =>
        _hasher.VerifyHashedPassword(UsuarioGenerico, hash, senha) != PasswordVerificationResult.Failed;
}
