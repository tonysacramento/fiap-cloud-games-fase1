using FCG.Domain.Comum;

namespace FCG.Domain.Promocoes;

/// <summary>
/// Agregado Promoção (contexto Loja).
/// Protege as regras de criação definidas no Event Storming do Fluxo 2.
/// </summary>
public class Promocao
{
    private const int DescontoMinimo = 1;
    private const int DescontoMaximo = 99;

    public Guid Id { get; private set; }
    public Guid JogoId { get; private set; }
    public int PercentualDesconto { get; private set; }
    public DateOnly Inicio { get; private set; }
    public DateOnly Fim { get; private set; }

    // Uma Promoção só nasce pelo método Criar, que confere as regras.
    private Promocao() { }

    /// <summary>
    /// Comando "Criar Promoção".
    /// Sucesso: evento "Promoção Criada". Regra violada: evento "Promoção Recusada".
    /// A regra "sem datas sobrepostas no mesmo jogo" depende do banco e é conferida na Application.
    /// </summary>
    public static Promocao Criar(Guid jogoId, int percentualDesconto, DateOnly inicio, DateOnly fim, DateOnly hoje)
    {
        if (jogoId == Guid.Empty)
            throw new RegraDeNegocioException("A promoção precisa estar vinculada a um jogo.");

        if (percentualDesconto < DescontoMinimo || percentualDesconto > DescontoMaximo)
            throw new RegraDeNegocioException("O desconto deve estar entre 1% e 99%.");

        // Início não pode ser retroativo, mas pode ser hoje.
        if (inicio < hoje)
            throw new RegraDeNegocioException("A data de início não pode ser retroativa.");

        // Fim igual ao início é permitido: promoção-relâmpago de um dia.
        if (fim < inicio)
            throw new RegraDeNegocioException("A data de fim deve ser igual ou posterior à data de início.");

        return new Promocao
        {
            Id = Guid.NewGuid(),
            JogoId = jogoId,
            PercentualDesconto = percentualDesconto,
            Inicio = inicio,
            Fim = fim
        };
    }

    /// <summary>
    /// A promoção vale do primeiro ao último dia, inclusive.
    /// Conferido no momento da aquisição (decisão: sem job agendado na Fase 1).
    /// </summary>
    public bool EstaVigente(DateOnly data) => data >= Inicio && data <= Fim;

    /// <summary>
    /// Regra "sem datas sobrepostas": duas promoções conflitam se tiverem pelo menos um dia em comum.
    /// Fronteira: terminar em 31/12 e a outra começar em 31/12 conflita; começar em 01/01 não.
    /// </summary>
    public bool ConflitaCom(Promocao outra) => Inicio <= outra.Fim && outra.Inicio <= Fim;

    /// <summary>
    /// Aplica o desconto sobre o preço do Jogo, arredondando para centavos.
    /// </summary>
    public decimal CalcularPrecoFinal(decimal precoDoJogo) =>
        Math.Round(precoDoJogo * (100 - PercentualDesconto) / 100m, 2, MidpointRounding.AwayFromZero);
}
