using FCG.Infrastructure.Seguranca;

namespace FCG.Infrastructure.Tests.Seguranca;

/// <summary>
/// Testes do hasher de senha com PBKDF2 (decisão do grupo; OWASP A02 - Falhas Criptográficas).
/// </summary>
public class HasherDeSenhaPbkdf2Tests
{
    private const string Senha = "Fiap@2026";
    private readonly HasherDeSenhaPbkdf2 _hasher = new();

    [Fact]
    public void Hash_nunca_deve_ser_igual_a_senha_digitada()
    {
        var hash = _hasher.GerarHash(Senha);

        Assert.NotEqual(Senha, hash);
        Assert.DoesNotContain(Senha, hash);
    }

    [Fact]
    public void Conferir_com_a_senha_certa_deve_ser_aceito()
    {
        var hash = _hasher.GerarHash(Senha);

        Assert.True(_hasher.Conferir(Senha, hash));
    }

    [Fact]
    public void Conferir_com_a_senha_errada_deve_ser_recusado()
    {
        var hash = _hasher.GerarHash(Senha);

        Assert.False(_hasher.Conferir("Fiap@2027", hash));
    }

    [Fact]
    public void Mesma_senha_deve_gerar_hashes_diferentes_por_causa_do_salt()
    {
        var hash1 = _hasher.GerarHash(Senha);
        var hash2 = _hasher.GerarHash(Senha);

        Assert.NotEqual(hash1, hash2);
        Assert.True(_hasher.Conferir(Senha, hash1));
        Assert.True(_hasher.Conferir(Senha, hash2));
    }
}
