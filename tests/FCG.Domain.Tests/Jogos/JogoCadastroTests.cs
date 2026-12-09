using FCG.Domain.Comum;
using FCG.Domain.Jogos;

namespace FCG.Domain.Tests.Jogos;

/// <summary>
/// Testes do cadastro de jogo (agregado Jogo, contexto Loja), escritos ANTES da implementação (TDD).
/// Regras do Event Storming do Fluxo 2:
///  - preço nunca negativo (jogos gratuitos, R$ 0,00, são permitidos: decisão do grupo)
///  - nome único: depende do banco, será testado no caso de uso da Application (Sprint 2)
/// </summary>
public class JogoCadastroTests
{
    [Fact]
    public void Cadastrar_jogo_com_nome_e_preco_validos_deve_ser_cadastrado()
    {
        var jogo = Jogo.Cadastrar("FIAP Quest", 49.90m);

        Assert.Equal("FIAP Quest", jogo.Nome);
        Assert.Equal(49.90m, jogo.Preco);
    }

    [Fact]
    public void Cadastrar_jogo_gratuito_deve_ser_cadastrado()
    {
        var jogo = Jogo.Cadastrar("FIAP Quest Demo", 0m);

        Assert.Equal(0m, jogo.Preco);
    }

    [Theory]
    [InlineData(-20.00)]  // preço negativo
    [InlineData(-0.01)]   // fronteira: o menor valor negativo
    public void Cadastrar_jogo_com_preco_negativo_deve_ser_recusado(double precoNegativo)
    {
        Assert.Throws<RegraDeNegocioException>(
            () => Jogo.Cadastrar("FIAP Quest", (decimal)precoNegativo));
    }
}
