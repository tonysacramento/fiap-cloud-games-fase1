using FCG.Application.Bibliotecas;
using FCG.Application.Comum;
using FCG.Application.Tests.Jogos;
using FCG.Application.Tests.Promocoes;
using FCG.Application.Tests.Usuarios;
using FCG.Domain.Bibliotecas;
using FCG.Domain.Comum;

namespace FCG.Application.Tests.Bibliotecas;

/// <summary>
/// Testes do caso de uso "Adquirir Jogo", escritos ANTES da implementação (TDD).
/// Roteiro definido pelo grupo:
///  1. o jogo existe na Loja?             → senão: 404 "Jogo não encontrado."
///  2. já está na biblioteca do usuário?  → "Este jogo já está na sua biblioteca."
///  3. adiciona à biblioteca e salva
/// Na Fase 1 é aquisição, sem preço: a promoção aparece no Catálogo. O Id do usuário vem do token (a API lê o "sub").
/// </summary>
public class AdquirirJogoTests
{
    private static readonly DateOnly Hoje = new(2026, 12, 18);

    private readonly Guid _tony = Guid.NewGuid();
    private readonly Guid _maria = Guid.NewGuid();
    private readonly Guid _zelda = Guid.NewGuid();
    private readonly Guid _mario = Guid.NewGuid();

    private readonly JogoRepositorioFalso _jogos = new();
    private readonly BibliotecaRepositorioFalso _bibliotecas = new();
    private readonly UnidadeDeTrabalhoFalsa _unidadeDeTrabalho = new();
    private readonly Biblioteca _bibliotecaDoTony;

    public AdquirirJogoTests()
    {
        _jogos.IdsExistentes.AddRange(new[] { _zelda, _mario });
        _bibliotecaDoTony = Biblioteca.Criar(_tony);
        _bibliotecas.Existentes.Add(_bibliotecaDoTony);
    }

    private AdquirirJogoCasoDeUso CriarCasoDeUso() =>
        new(_jogos, _bibliotecas, _unidadeDeTrabalho, new RelogioFalso(Hoje));

    // 1
    [Fact]
    public async Task Adquirir_jogo_com_biblioteca_vazia_deve_adicionar_e_salvar()
    {
        await CriarCasoDeUso().ExecutarAsync(new AdquirirJogoEntrada(_tony, _zelda));

        var item = Assert.Single(_bibliotecaDoTony.Itens);
        Assert.Equal(_zelda, item.JogoId);
        Assert.Equal(1, _unidadeDeTrabalho.VezesSalvo);
    }

    // 2
    [Fact]
    public async Task Adquirir_outro_jogo_deve_manter_os_jogos_que_ja_estavam_na_biblioteca()
    {
        _bibliotecaDoTony.Adquirir(_zelda, new DateTime(2026, 12, 1));

        await CriarCasoDeUso().ExecutarAsync(new AdquirirJogoEntrada(_tony, _mario));

        Assert.Equal(2, _bibliotecaDoTony.Itens.Count);
        Assert.Contains(_bibliotecaDoTony.Itens, item => item.JogoId == _zelda);
        Assert.Contains(_bibliotecaDoTony.Itens, item => item.JogoId == _mario);
    }

    // 3
    [Fact]
    public async Task Adquirir_jogo_inexistente_deve_ser_recusado_com_nao_encontrado_e_nada_e_salvo()
    {
        var erro = await Assert.ThrowsAsync<RecursoNaoEncontradoException>(
            () => CriarCasoDeUso().ExecutarAsync(new AdquirirJogoEntrada(_tony, Guid.NewGuid())));

        Assert.Equal("Jogo não encontrado.", erro.Message);
        Assert.Empty(_bibliotecaDoTony.Itens);
        Assert.Equal(0, _unidadeDeTrabalho.VezesSalvo);
    }

    // 4
    [Fact]
    public async Task Adquirir_jogo_que_ja_esta_na_biblioteca_deve_ser_recusado_e_nada_e_salvo()
    {
        _bibliotecaDoTony.Adquirir(_zelda, new DateTime(2026, 12, 1));

        var erro = await Assert.ThrowsAsync<RegraDeNegocioException>(
            () => CriarCasoDeUso().ExecutarAsync(new AdquirirJogoEntrada(_tony, _zelda)));

        Assert.Equal("Este jogo já está na sua biblioteca.", erro.Message);
        Assert.Single(_bibliotecaDoTony.Itens);
        Assert.Equal(0, _unidadeDeTrabalho.VezesSalvo);
    }

    // 5
    [Fact]
    public async Task Adquirir_jogo_que_outro_usuario_ja_tem_deve_salvar()
    {
        var bibliotecaDaMaria = Biblioteca.Criar(_maria);
        bibliotecaDaMaria.Adquirir(_zelda, new DateTime(2026, 12, 1));
        _bibliotecas.Existentes.Add(bibliotecaDaMaria);

        await CriarCasoDeUso().ExecutarAsync(new AdquirirJogoEntrada(_tony, _zelda));

        Assert.Single(_bibliotecaDoTony.Itens);
        Assert.Single(bibliotecaDaMaria.Itens);
        Assert.Equal(1, _unidadeDeTrabalho.VezesSalvo);
    }
}
