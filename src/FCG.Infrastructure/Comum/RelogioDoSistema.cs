using FCG.Application.Abstracoes;

namespace FCG.Infrastructure.Comum;

/// <summary>O relógio de verdade: a data de hoje do servidor.</summary>
internal class RelogioDoSistema : IRelogio
{
    public DateOnly Hoje => DateOnly.FromDateTime(DateTime.Now);
    public DateTime Agora => DateTime.Now;
}
