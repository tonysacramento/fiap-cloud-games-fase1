using FCG.Application.Comum;
using FCG.Application.Promocoes;
using FCG.Application.Tests.Jogos;
using FCG.Application.Tests.Usuarios;
using FCG.Domain.Comum;
using FCG.Domain.Promocoes;

namespace FCG.Application.Tests.Promocoes;

/// <summary>
/// Testes do caso de uso "Criar Promoção" (contexto Loja), escritos ANTES da implementação (TDD).
/// Roteiro definido pelo grupo:
///  1. o jogo existe?                 → senão: 404 "Jogo não encontrado."
///  2. Promocao.Criar                 → o domínio valida desconto e datas
///  3. o período conflita com outra?  → "Já existe uma promoção válida para este jogo nesse período."
///  4. salva a promoção
/// Conflito = algum dia em comum, no MESMO jogo (o último dia de uma e o primeiro da outra iguais também conflita).
/// </summary>
public class CriarPromocaoTests
{
    private static readonly DateOnly Hoje = new(2026, 12, 17);
    private const string MensagemConflito = "Já existe uma promoção válida para este jogo nesse período.";

    private readonly Guid _jogoId = Guid.NewGuid();
    private readonly JogoRepositorioFalso _jogos = new();
    private readonly PromocaoRepositorioFalso _promocoes = new();
    private readonly UnidadeDeTrabalhoFalsa _unidadeDeTrabalho = new();

    public CriarPromocaoTests() => _jogos.IdsExistentes.Add(_jogoId);

    private CriarPromocaoCasoDeUso CriarCasoDeUso() =>
        new(_jogos, _promocoes, _unidadeDeTrabalho, new RelogioFalso(Hoje));

    private void JaExistePromocao(Guid jogoId, DateOnly inicio, DateOnly fim) =>
        _promocoes.Existentes.Add(Promocao.Criar(jogoId, 15, inicio, fim, Hoje));

    private static DateOnly Dia(int mes, int dia) => new(mes == 1 ? 2027 : 2026, mes, dia);

    private void AssertNadaSalvo()
    {
        Assert.Empty(_promocoes.Adicionadas);
        Assert.Equal(0, _unidadeDeTrabalho.VezesSalvo);
    }

    // 1
    [Fact]
    public async Task Criar_promocao_para_jogo_existente_sem_conflito_deve_salvar()
    {
        var promocaoId = await CriarCasoDeUso().ExecutarAsync(
            new CriarPromocaoEntrada(_jogoId, 20, Dia(12, 20), Dia(12, 31)));

        var promocao = Assert.Single(_promocoes.Adicionadas);
        Assert.Equal(promocaoId, promocao.Id);
        Assert.Equal(_jogoId, promocao.JogoId);
        Assert.Equal(1, _unidadeDeTrabalho.VezesSalvo);
    }

    // 2
    [Fact]
    public async Task Criar_promocao_para_jogo_inexistente_deve_ser_recusado_com_nao_encontrado()
    {
        var erro = await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => CriarCasoDeUso().ExecutarAsync(
            new CriarPromocaoEntrada(Guid.NewGuid(), 20, Dia(12, 20), Dia(12, 31))));

        Assert.Equal("Jogo não encontrado.", erro.Message);
        AssertNadaSalvo();
    }

    // 3, 4 e 5
    [Theory]
    [InlineData(12, 22, 12, 28)]  // 3: nova totalmente dentro da existente (20/12 a 31/12)
    [InlineData(12, 25, 1, 5)]    // 4: cruzamento parcial (25/12 a 05/01)
    [InlineData(12, 31, 1, 10)]   // 5: fronteira, a nova começa no último dia da existente (31/12)
    public async Task Criar_promocao_com_periodo_em_conflito_no_mesmo_jogo_deve_ser_recusado(
        int mesInicio, int diaInicio, int mesFim, int diaFim)
    {
        JaExistePromocao(_jogoId, Dia(12, 20), Dia(12, 31));

        var erro = await Assert.ThrowsAsync<RegraDeNegocioException>(() => CriarCasoDeUso().ExecutarAsync(
            new CriarPromocaoEntrada(_jogoId, 20, Dia(mesInicio, diaInicio), Dia(mesFim, diaFim))));

        Assert.Equal(MensagemConflito, erro.Message);
        AssertNadaSalvo();
    }

    // 6
    [Fact]
    public async Task Criar_promocao_que_comeca_no_dia_seguinte_ao_fim_da_existente_deve_salvar()
    {
        JaExistePromocao(_jogoId, Dia(12, 20), Dia(12, 31));

        await CriarCasoDeUso().ExecutarAsync(new CriarPromocaoEntrada(_jogoId, 20, Dia(1, 1), Dia(1, 10)));

        Assert.Single(_promocoes.Adicionadas);
    }

    // 7
    [Fact]
    public async Task Criar_promocao_no_mesmo_periodo_de_promocao_de_outro_jogo_deve_salvar()
    {
        JaExistePromocao(Guid.NewGuid(), Dia(12, 20), Dia(12, 31));

        await CriarCasoDeUso().ExecutarAsync(new CriarPromocaoEntrada(_jogoId, 20, Dia(12, 20), Dia(12, 31)));

        Assert.Single(_promocoes.Adicionadas);
    }

    // 8
    [Fact]
    public async Task Criar_promocao_com_desconto_invalido_deve_ser_recusado_e_nada_e_salvo()
    {
        await Assert.ThrowsAsync<RegraDeNegocioException>(() => CriarCasoDeUso().ExecutarAsync(
            new CriarPromocaoEntrada(_jogoId, 150, Dia(12, 20), Dia(12, 31))));

        AssertNadaSalvo();
    }
}
