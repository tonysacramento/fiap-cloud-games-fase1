using FCG.Domain.Comum;

namespace FCG.Domain.Bibliotecas;

/// <summary>
/// Agregado Biblioteca (contexto Conta): os jogos adquiridos por um usuário.
/// Protege a regra do Event Storming do Fluxo 2: o mesmo jogo não pode ser adquirido duas vezes.
/// </summary>
public class Biblioteca
{
    private readonly List<ItemBiblioteca> _itens = new();

    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }

    // Somente leitura: de fora, ninguém adiciona ou remove itens sem passar pelo Adquirir.
    public IReadOnlyCollection<ItemBiblioteca> Itens => _itens.AsReadOnly();

    private Biblioteca() { }

    public static Biblioteca Criar(Guid usuarioId) =>
        new() { Id = Guid.NewGuid(), UsuarioId = usuarioId };

    /// <summary>
    /// Comando "Adquirir Jogo".
    /// Sucesso: evento "Jogo Adquirido". Regra violada: evento "Aquisição Recusada".
    /// </summary>
    public void Adquirir(Guid jogoId, DateTime dataAquisicao)
    {
        if (_itens.Any(item => item.JogoId == jogoId))
            throw new RegraDeNegocioException("Este jogo já está na sua biblioteca.");

        _itens.Add(new ItemBiblioteca(jogoId, dataAquisicao));
    }
}
