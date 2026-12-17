using FCG.Domain.Comum;

namespace FCG.Domain.Jogos;

/// <summary>
/// Agregado Jogo (contexto Loja).
/// Protege as regras de cadastro definidas no Event Storming do Fluxo 2.
/// </summary>
public class Jogo
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public decimal Preco { get; private set; }

    // Um Jogo só nasce pelo método Cadastrar, que confere as regras.
    private Jogo() { }

    /// <summary>
    /// Comando "Cadastrar Jogo".
    /// Sucesso: evento "Jogo Cadastrado". Regra violada: evento "Cadastro de Jogo Recusado".
    /// A regra "nome único" depende do banco e é conferida no caso de uso da Application.
    /// </summary>
    public static Jogo Cadastrar(string nome, decimal preco)
    {
        // Nome vazio ou só com espaços não identifica jogo nenhum na loja.
        if (string.IsNullOrWhiteSpace(nome))
            throw new RegraDeNegocioException("O nome do jogo não pode ser vazio.");

        // Jogos gratuitos (R$ 0,00) são permitidos: por isso "menor que zero", e não "menor ou igual".
        if (preco < 0)
            throw new RegraDeNegocioException("O preço do jogo não pode ser negativo.");

        return new Jogo
        {
            Id = Guid.NewGuid(),
            Nome = nome.Trim(), // " Zelda " é gravado como "Zelda"
            Preco = preco
        };
    }
}
