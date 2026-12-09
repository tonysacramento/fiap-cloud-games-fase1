using FCG.Domain.Usuarios;

namespace FCG.Domain.Tests.Usuarios;

/// <summary>Hasher simples, só para testes do domínio. Nunca usar em produção.</summary>
internal sealed class HasherDeSenhaFalso : IHasherDeSenha
{
    public string GerarHash(string senha) => $"hash::{senha}";
    public bool Conferir(string senha, string hash) => hash == GerarHash(senha);
}
