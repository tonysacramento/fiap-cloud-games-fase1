using FCG.Domain.Bibliotecas;
using FCG.Domain.Comum;

namespace FCG.Domain.Tests.Bibliotecas;

/// <summary>
/// Testes do agregado Biblioteca (contexto Conta), escritos ANTES da implementação (TDD).
/// Regra do Event Storming do Fluxo 2: o mesmo jogo não pode ser adquirido duas vezes.
/// Decisão do context map (opção A): a Biblioteca guarda só o Id do jogo e a data da aquisição;
/// o nome do jogo vem sempre atualizado do contexto Loja.
/// </summary>
public class BibliotecaTests
{
    private static readonly Guid UsuarioId = Guid.NewGuid();
    private static readonly Guid FiapQuest = Guid.NewGuid();
    private static readonly Guid FiapRacing = Guid.NewGuid();
    private static readonly DateTime Hoje = new(2026, 12, 14);

    [Fact]
    public void Biblioteca_nova_deve_comecar_vazia()
    {
        var biblioteca = Biblioteca.Criar(UsuarioId);

        Assert.Equal(UsuarioId, biblioteca.UsuarioId);
        Assert.Empty(biblioteca.Itens);
    }

    [Fact]
    public void Adquirir_jogo_que_o_usuario_ainda_nao_tem_deve_adiciona_lo_a_biblioteca()
    {
        var biblioteca = Biblioteca.Criar(UsuarioId);

        biblioteca.Adquirir(FiapQuest, Hoje);

        var item = Assert.Single(biblioteca.Itens);
        Assert.Equal(FiapQuest, item.JogoId);
        Assert.Equal(Hoje, item.DataAquisicao);
    }

    [Fact]
    public void Adquirir_jogo_que_ja_esta_na_biblioteca_deve_ser_recusado()
    {
        var biblioteca = Biblioteca.Criar(UsuarioId);
        biblioteca.Adquirir(FiapQuest, Hoje);

        var erro = Assert.Throws<RegraDeNegocioException>(
            () => biblioteca.Adquirir(FiapQuest, Hoje.AddDays(1)));

        Assert.Equal("Este jogo já está na sua biblioteca.", erro.Message); // mensagem informativa ao usuário
        Assert.Single(biblioteca.Itens); // o jogo não foi adicionado de novo
    }

    [Fact]
    public void Adquirir_dois_jogos_diferentes_deve_adicionar_os_dois()
    {
        var biblioteca = Biblioteca.Criar(UsuarioId);

        biblioteca.Adquirir(FiapQuest, Hoje);
        biblioteca.Adquirir(FiapRacing, Hoje);

        Assert.Equal(2, biblioteca.Itens.Count);
    }
}
