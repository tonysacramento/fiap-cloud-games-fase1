using FCG.Application.Jogos;
using FCG.Application.Tests.Promocoes;
using FCG.Domain.Jogos;
using FCG.Domain.Promocoes;

namespace FCG.Application.Tests.Jogos;

/// <summary>
/// Testes do read model "Catálogo de Jogos", escritos ANTES da implementação (TDD).
/// Decisões do grupo:
///  - aberto a todos (vitrine), sem login
///  - cada jogo mostra Id, Nome, Preço e a promoção vigente HOJE (desconto, preço final, válida até)
///  - sem promoção vigente: desconto e válida até vêm null; preço final = preço
/// </summary>
public class ConsultarCatalogoTests
{
    private static readonly DateOnly Hoje = new(2026, 12, 18);

    private readonly JogoRepositorioFalso _jogos = new();
    private readonly PromocaoRepositorioFalso _promocoes = new();

    private ConsultarCatalogoCasoDeUso CriarCasoDeUso() => new(_jogos, _promocoes, new RelogioFalso(Hoje));

    private Jogo NaLoja(string nome, decimal preco)
    {
        var jogo = Jogo.Cadastrar(nome, preco);
        _jogos.Cadastrados.Add(jogo);
        return jogo;
    }

    // A promoção é criada "no passado" (no dia do início) para podermos testar promoções já encerradas.
    private void ComPromocao(Jogo jogo, int desconto, DateOnly inicio, DateOnly fim) =>
        _promocoes.Existentes.Add(Promocao.Criar(jogo.Id, desconto, inicio, fim, hoje: inicio));

    private static DateOnly Dia(int dia) => new(2026, 12, dia);

    // 1
    [Fact]
    public async Task Jogo_com_promocao_vigente_deve_mostrar_desconto_preco_final_e_validade()
    {
        var zelda = NaLoja("Zelda", 199.90m);
        ComPromocao(zelda, 20, Dia(10), Dia(31));

        var item = Assert.Single(await CriarCasoDeUso().ExecutarAsync());

        Assert.Equal(zelda.Id, item.Id);
        Assert.Equal("Zelda", item.Nome);
        Assert.Equal(199.90m, item.Preco);
        Assert.Equal(20, item.Desconto);
        Assert.Equal(159.92m, item.PrecoFinal);
        Assert.Equal(Dia(31), item.PromocaoAte);
    }

    // 2
    [Fact]
    public async Task Jogo_sem_promocao_deve_mostrar_campos_da_promocao_nulos_e_preco_final_igual_ao_preco()
    {
        NaLoja("Mario", 149.90m);

        var item = Assert.Single(await CriarCasoDeUso().ExecutarAsync());

        Assert.Null(item.Desconto);
        Assert.Null(item.PromocaoAte);
        Assert.Equal(149.90m, item.PrecoFinal);
    }

    // 3, 4 e 5
    [Theory]
    [InlineData(1, 17, false)]   // 3: acabou ontem → sem promoção
    [InlineData(19, 31, false)]  // 4: começa amanhã → ainda não vale
    [InlineData(10, 18, true)]   // 5: fronteira, termina hoje → o último dia vale
    public async Task Promocao_so_aparece_no_catalogo_se_estiver_vigente_hoje(int diaInicio, int diaFim, bool deveAparecer)
    {
        var zelda = NaLoja("Zelda", 199.90m);
        ComPromocao(zelda, 20, Dia(diaInicio), Dia(diaFim));

        var item = Assert.Single(await CriarCasoDeUso().ExecutarAsync());

        if (deveAparecer)
        {
            Assert.Equal(20, item.Desconto);
            Assert.Equal(159.92m, item.PrecoFinal);
        }
        else
        {
            Assert.Null(item.Desconto);
            Assert.Equal(199.90m, item.PrecoFinal);
        }
    }

    // 6
    [Fact]
    public async Task Loja_sem_jogos_deve_devolver_lista_vazia()
    {
        Assert.Empty(await CriarCasoDeUso().ExecutarAsync());
    }
}
