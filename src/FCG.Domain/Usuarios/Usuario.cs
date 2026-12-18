using System.Text.RegularExpressions;
using FCG.Domain.Comum;

namespace FCG.Domain.Usuarios;

/// <summary>
/// Agregado Usuário (contexto Conta).
/// Protege as regras de cadastro definidas no Event Storming do Fluxo 1.
/// </summary>
public class Usuario
{
    private const int TamanhoMinimoSenha = 8;
    private const int MesesParaExclusao = 6;

    private static readonly Regex FormatoEmail =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string SenhaHash { get; private set; } = string.Empty;
    public Perfil Perfil { get; private set; }
    public Situacao Situacao { get; private set; }
    public DateTime? DataInativacao { get; private set; }

    // Construtor privado: um Usuário só nasce pelo método Cadastrar,
    // que garante que todas as regras foram conferidas.
    private Usuario() { }

    /// <summary>
    /// Comando "Cadastrar Usuário".
    /// Sucesso: evento "Usuário Cadastrado". Regra violada: evento "Cadastro Recusado".
    /// </summary>
    public static Usuario Cadastrar(string nome, string email, string senha, IHasherDeSenha hasher)
    {
        ValidarEmail(email);
        ValidarSenha(senha);

        return new Usuario
        {
            Id = Guid.NewGuid(),
            Nome = nome,
            Email = email,
            SenhaHash = hasher.GerarHash(senha),
            Perfil = Perfil.Usuario,
            Situacao = Situacao.Ativo
        };
    }

    /// <summary>
    /// Comando "Promover Usuário a Administrador".
    /// Regra: o usuário precisa estar ativo para ser promovido.
    /// </summary>
    public void Promover()
    {
        if (Situacao != Situacao.Ativo)
            throw new RegraDeNegocioException("Só um usuário ativo pode ser promovido a administrador.");

        Perfil = Perfil.Administrador;
    }

    /// <summary>
    /// Comando "Inativar Usuário".
    /// Regra: para inativar, o usuário deve estar ativo.
    /// </summary>
    public void Inativar(DateTime dataInativacao)
    {
        if (Situacao != Situacao.Ativo)
            throw new RegraDeNegocioException("O usuário já está inativo.");

        Situacao = Situacao.Inativo;
        DataInativacao = dataInativacao;
    }

    private static void ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !FormatoEmail.IsMatch(email))
            throw new RegraDeNegocioException("O e-mail informado não tem um formato válido.");
    }

    private static void ValidarSenha(string senha)
    {
        var senhaForte =
            !string.IsNullOrEmpty(senha)
            && senha.Length >= TamanhoMinimoSenha
            && senha.Any(char.IsLetter)
            && senha.Any(char.IsDigit)
            && senha.Any(c => !char.IsLetterOrDigit(c))
            && !senha.Any(char.IsWhiteSpace);

        if (!senhaForte)
            throw new RegraDeNegocioException(
                "A senha deve ter no mínimo 8 caracteres, com letras, números e caracteres especiais, e não pode conter espaços.");
    }

    /// <summary>
    /// Comando "Reativar Usuário".
    /// Regra: só pode ser reativado se estiver inativo há menos de 6 meses.
    /// </summary>
    public void Reativar(DateTime hoje)
    {
        if (Situacao != Situacao.Inativo)
            throw new RegraDeNegocioException("O usuário já está ativo.");

        if (CompletouPrazoDeInatividade(hoje))
            throw new RegraDeNegocioException(
                "O usuário está inativo há 6 meses ou mais e não pode mais ser reativado.");

        Situacao = Situacao.Ativo;
        DataInativacao = null;
    }

    /// <summary>
    /// Regra do comando "Excluir Usuário": só pode ser excluído se estiver inativo há 6 meses ou mais.
    /// A remoção em si é feita pelo repositório, depois desta validação.
    /// </summary>
    public void ValidarExclusao(DateTime hoje)
    {
        if (Situacao != Situacao.Inativo || !CompletouPrazoDeInatividade(hoje))
            throw new RegraDeNegocioException(
                "Só pode ser excluído o usuário inativo há 6 meses ou mais.");
    }

    /// <summary>Dia a partir do qual o usuário inativo pode ser excluído (null se estiver ativo).</summary>
    public DateTime? PodeSerExcluidoAPartirDe => DataInativacao?.AddMonths(MesesParaExclusao);

    // No dia exato dos 6 meses o prazo já está completo (decisão do grupo).
    private bool CompletouPrazoDeInatividade(DateTime hoje) =>
        DataInativacao.HasValue && hoje >= DataInativacao.Value.AddMonths(MesesParaExclusao);
}
