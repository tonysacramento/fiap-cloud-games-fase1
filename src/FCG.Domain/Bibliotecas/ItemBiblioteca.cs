namespace FCG.Domain.Bibliotecas;

/// <summary>
/// Um jogo adquirido pelo usuário.
/// Guarda só o Id do jogo (que nunca muda) e a data da aquisição.
/// O nome e o preço ficam no contexto Loja.
/// </summary>
public class ItemBiblioteca
{
    public Guid JogoId { get; private set; }
    public DateTime DataAquisicao { get; private set; }

    internal ItemBiblioteca(Guid jogoId, DateTime dataAquisicao)
    {
        JogoId = jogoId;
        DataAquisicao = dataAquisicao;
    }
}
