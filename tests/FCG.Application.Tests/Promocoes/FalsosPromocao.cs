using FCG.Application.Abstracoes;
using FCG.Domain.Promocoes;

namespace FCG.Application.Tests.Promocoes;

/// <summary>Promoções "de mentira", em memória. Só guarda e devolve: a regra do conflito fica no domínio.</summary>
internal sealed class PromocaoRepositorioFalso : IPromocaoRepositorio
{
    public List<Promocao> Existentes { get; } = new();
    public List<Promocao> Adicionadas { get; } = new();

    public Task<IReadOnlyList<Promocao>> ListarPorJogoAsync(Guid jogoId) =>
        Task.FromResult<IReadOnlyList<Promocao>>(Existentes.Where(p => p.JogoId == jogoId).ToList());

    public Task<IReadOnlyList<Promocao>> ListarAsync() => Task.FromResult<IReadOnlyList<Promocao>>(Existentes);

    public void Adicionar(Promocao promocao) => Adicionadas.Add(promocao);
}

/// <summary>Relógio parado numa data fixa, para os testes não dependerem do dia em que rodam.</summary>
internal sealed class RelogioFalso : IRelogio
{
    public RelogioFalso(DateOnly hoje) => Hoje = hoje;
    public DateOnly Hoje { get; }
    public DateTime Agora => Hoje.ToDateTime(new TimeOnly(10, 0));
}
