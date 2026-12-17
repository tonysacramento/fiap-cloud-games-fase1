using FCG.Application.Abstracoes;
using FCG.Application.Comum;
using FCG.Domain.Usuarios;

namespace FCG.Application.Usuarios;

public record AutenticarUsuarioEntrada(string Email, string Senha);

/// <summary>
/// Caso de uso "Autenticar Usuário".
/// Sucesso: evento "Usuário Autenticado" (devolve o token). Falha: evento "Autenticação Recusada".
/// </summary>
public class AutenticarUsuarioCasoDeUso
{
    // Mesma mensagem para e-mail inexistente e senha errada: evita a enumeração de usuários.
    private const string MensagemGenerica = "E-mail ou senha inválidos.";

    private readonly IUsuarioRepositorio _usuarios;
    private readonly IHasherDeSenha _hasher;
    private readonly IGeradorDeToken _geradorDeToken;

    public AutenticarUsuarioCasoDeUso(IUsuarioRepositorio usuarios, IHasherDeSenha hasher, IGeradorDeToken geradorDeToken)
    {
        _usuarios = usuarios;
        _hasher = hasher;
        _geradorDeToken = geradorDeToken;
    }

    public async Task<string> ExecutarAsync(AutenticarUsuarioEntrada entrada)
    {
        var usuario = await _usuarios.ObterPorEmailAsync(entrada.Email);

        // 1. E-mail inexistente ou senha errada: a mesma resposta para os dois casos.
        if (usuario is null || !_hasher.Conferir(entrada.Senha, usuario.SenhaHash))
            throw new AutenticacaoRecusadaException(MensagemGenerica);

        // 2. Só quem acertou a senha descobre que a conta está inativa.
        if (usuario.Situacao == Situacao.Inativo)
            throw new AutenticacaoRecusadaException("Sua conta está inativa. Solicite a reativação.");

        // 3. Tudo certo: a Infra monta o JWT.
        return _geradorDeToken.Gerar(usuario);
    }
}
