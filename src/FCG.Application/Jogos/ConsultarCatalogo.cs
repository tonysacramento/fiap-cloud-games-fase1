using FCG.Application.Abstracoes;

namespace FCG.Application.Jogos;

/// <summary>
/// Um jogo como aparece na vitrine. Sem promoção vigente: Desconto e PromocaoAte são null
/// (null diz "não tem" sem mudar o tipo do campo) e PrecoFinal = Preco.
/// </summary>
public record ItemCatalogo(Guid Id, string Nome, decimal Preco, int? Desconto, decimal PrecoFinal, DateOnly? PromocaoAte);

/// <summary>
/// Read model "Catálogo de Jogos" (contexto Loja). Só lê, não altera nada. Aberto a todos, sem login.
/// É aqui que a promoção aparece na Fase 1: mostrar o preço não é vender.
/// </summary>
public class ConsultarCatalogoCasoDeUso
{
    private readonly IJogoRepositorio _jogos;
    private readonly IPromocaoRepositorio _promocoes;
    private readonly IRelogio _relogio;

    public ConsultarCatalogoCasoDeUso(IJogoRepositorio jogos, IPromocaoRepositorio promocoes, IRelogio relogio)
    {
        _jogos = jogos;
        _promocoes = promocoes;
        _relogio = relogio;
    }

    public async Task<IReadOnlyList<ItemCatalogo>> ExecutarAsync()
    {
        var hoje = _relogio.Hoje;
        var jogos = await _jogos.ListarAsync();

        // Quem decide se a promoção vale hoje é o domínio (EstaVigente). Como as datas não se
        // sobrepõem no mesmo jogo, há no máximo uma vigente por jogo.
        var vigentes = (await _promocoes.ListarAsync())
            .Where(promocao => promocao.EstaVigente(hoje))
            .ToDictionary(promocao => promocao.JogoId);

        return jogos
            .Select(jogo => vigentes.TryGetValue(jogo.Id, out var promocao)
                ? new ItemCatalogo(jogo.Id, jogo.Nome, jogo.Preco,
                    promocao.PercentualDesconto, promocao.CalcularPrecoFinal(jogo.Preco), promocao.Fim)
                : new ItemCatalogo(jogo.Id, jogo.Nome, jogo.Preco, null, jogo.Preco, null))
            .ToList();
    }
}
