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
            && senha.Any(c => !char.IsLetterOrDigit(c));

        if (!senhaForte)
            throw new RegraDeNegocioException(
                "A senha deve ter no mínimo 8 caracteres, com letras, números e caracteres especiais.");
    }
}
