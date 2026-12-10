using FCG.Domain.Comum;
using FCG.Domain.Promocoes;

namespace FCG.Domain.Tests.Promocoes;

/// <summary>
/// Testes do agregado Promoção (contexto Loja), escritos ANTES da implementação (TDD).
/// Regras do Event Storming do Fluxo 2:
///  - vale para um jogo
///  - desconto inteiro entre 1% e 99%
///  - início nunca retroativo (pode começar hoje)
///  - fim igual ou posterior ao início (promoção-relâmpago de um dia é permitida)
///  - início e fim obrigatórios: garantido pelo tipo DateOnly, que não aceita valor vazio
///  - sem datas sobrepostas no mesmo jogo: depende do banco, fica para a Application (Sprint 2)
/// Comportamentos:
///  - confere se está vigente numa data (sem job)
///  - calcula o preço final a partir do preço do Jogo
/// </summary>
public class PromocaoTests
{
    private static readonly Guid JogoId = Guid.NewGuid();
    private static readonly DateOnly Hoje = new(2026, 12, 10);
    private static readonly DateOnly Inicio = new(2026, 12, 20);
    private static readonly DateOnly Fim = new(2026, 12, 31);

    private static Promocao NovaPromocao(int desconto = 20) =>
        Promocao.Criar(JogoId, desconto, Inicio, Fim, Hoje);

    // ---------- Caminho feliz ----------

    [Fact]
    public void Criar_promocao_com_dados_validos_deve_ser_criada()
    {
        var promocao = NovaPromocao();

        Assert.Equal(JogoId, promocao.JogoId);
        Assert.Equal(20, promocao.PercentualDesconto);
        Assert.Equal(Inicio, promocao.Inicio);
        Assert.Equal(Fim, promocao.Fim);
    }

    // ---------- Regra: desconto entre 1% e 99% ----------

    [Theory]
    [InlineData(1)]   // fronteira: menor permitido
    [InlineData(99)]  // fronteira: maior permitido
    public void Criar_promocao_com_desconto_na_fronteira_deve_ser_criada(int desconto)
    {
        var promocao = NovaPromocao(desconto);

        Assert.Equal(desconto, promocao.PercentualDesconto);
    }

    [Theory]
    [InlineData(0)]    // logo abaixo do menor
    [InlineData(100)]  // logo acima do maior (o jogo ficaria de graça)
    public void Criar_promocao_com_desconto_fora_da_faixa_deve_ser_recusada(int desconto)
    {
        Assert.Throws<RegraDeNegocioException>(() => NovaPromocao(desconto));
    }

    // ---------- Regra: vale para um jogo ----------

    [Fact]
    public void Criar_promocao_sem_jogo_deve_ser_recusada()
    {
        Assert.Throws<RegraDeNegocioException>(
            () => Promocao.Criar(Guid.Empty, 20, Inicio, Fim, Hoje));
    }

    // ---------- Regra: início nunca retroativo ----------

    [Fact]
    public void Criar_promocao_comecando_hoje_deve_ser_criada()
    {
        var promocao = Promocao.Criar(JogoId, 20, Hoje, Fim, Hoje);

        Assert.Equal(Hoje, promocao.Inicio);
    }

    [Fact]
    public void Criar_promocao_comecando_ontem_deve_ser_recusada()
    {
        var ontem = Hoje.AddDays(-1);

        Assert.Throws<RegraDeNegocioException>(
            () => Promocao.Criar(JogoId, 20, ontem, Fim, Hoje));
    }

    // ---------- Regra: fim igual ou posterior ao início ----------

    [Fact]
    public void Criar_promocao_relampago_de_um_dia_deve_ser_criada()
    {
        var promocao = Promocao.Criar(JogoId, 20, Inicio, Inicio, Hoje);

        Assert.Equal(promocao.Inicio, promocao.Fim);
    }

    [Fact]
    public void Criar_promocao_que_termina_antes_de_comecar_deve_ser_recusada()
    {
        var umDiaAntesDoInicio = Inicio.AddDays(-1);

        Assert.Throws<RegraDeNegocioException>(
            () => Promocao.Criar(JogoId, 20, Inicio, umDiaAntesDoInicio, Hoje));
    }

    // ---------- Comportamento: está vigente? ----------

    [Theory]
    [InlineData(2026, 12, 20, true)]   // primeiro dia
    [InlineData(2026, 12, 25, true)]   // no meio
    [InlineData(2026, 12, 31, true)]   // último dia
    [InlineData(2026, 12, 19, false)]  // um dia antes de começar
    [InlineData(2027, 1, 1, false)]    // um dia depois de terminar
    public void Promocao_deve_estar_vigente_somente_entre_inicio_e_fim(int ano, int mes, int dia, bool esperado)
    {
        var promocao = NovaPromocao();

        Assert.Equal(esperado, promocao.EstaVigente(new DateOnly(ano, mes, dia)));
    }

    // ---------- Comportamento: preço final ----------

    [Theory]
    [InlineData(50.00, 20, 40.00)]
    [InlineData(49.90, 10, 44.91)]
    [InlineData(0.00, 50, 0.00)]  // jogo gratuito continua gratuito
    public void Calcular_preco_final_deve_aplicar_o_desconto(double precoDoJogo, int desconto, double precoEsperado)
    {
        var promocao = NovaPromocao(desconto);

        Assert.Equal((decimal)precoEsperado, promocao.CalcularPrecoFinal((decimal)precoDoJogo));
    }
}
