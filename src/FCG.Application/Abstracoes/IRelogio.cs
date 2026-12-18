namespace FCG.Application.Abstracoes;

/// <summary>
/// "Que dia é hoje?". Fica atrás de uma interface para os testes poderem parar o tempo numa data fixa.
/// </summary>
public interface IRelogio
{
    DateOnly Hoje { get; }
    DateTime Agora { get; }
}
