using FCG.Application.Comum;
using FCG.Application.Usuarios;
using FCG.Domain.Usuarios;

namespace FCG.Application.Tests.Usuarios;

/// <summary>
/// Testes do caso de uso "Autenticar Usuário", escritos ANTES da implementação (TDD).
/// Decisões do grupo:
///  - e-mail inexistente e senha errada recebem a MESMA mensagem (evita enumeração de usuários)
///  - a senha é conferida ANTES da situação: só quem acerta a senha descobre que a conta está inativa
///  - bloqueio por tentativas fica para fase futura
/// </summary>
public class AutenticarUsuarioTests
{
    private const string Email = "tony@fiap.com.br";
    private const string Senha = "Fiap@2026";
    private const string MensagemGenerica = "E-mail ou senha inválidos.";

    private readonly UsuarioRepositorioFalso _usuarios = new();
    private readonly HasherDeSenhaFalso _hasher = new();

    private AutenticarUsuarioCasoDeUso CriarCasoDeUso() =>
        new(_usuarios, _hasher, new GeradorDeTokenFalso());

    private Usuario UsuarioCadastrado()
    {
        var usuario = Usuario.Cadastrar("Tony", Email, Senha, _hasher);
        _usuarios.Existentes.Add(usuario);
        return usuario;
    }

    [Fact]
    public async Task Email_e_senha_certos_com_usuario_ativo_deve_receber_o_token()
    {
        var usuario = UsuarioCadastrado();

        var token = await CriarCasoDeUso().ExecutarAsync(new AutenticarUsuarioEntrada(Email, Senha));

        Assert.Equal($"token-de::{usuario.Id}", token);
    }

    [Fact]
    public async Task Email_que_nao_existe_deve_ser_recusado_com_a_mensagem_generica()
    {
        var erro = await Assert.ThrowsAsync<AutenticacaoRecusadaException>(
            () => CriarCasoDeUso().ExecutarAsync(new AutenticarUsuarioEntrada("ninguem@fiap.com.br", Senha)));

        Assert.Equal(MensagemGenerica, erro.Message);
    }

    [Fact]
    public async Task Senha_errada_deve_ser_recusada_com_a_mensagem_generica()
    {
        UsuarioCadastrado();

        var erro = await Assert.ThrowsAsync<AutenticacaoRecusadaException>(
            () => CriarCasoDeUso().ExecutarAsync(new AutenticarUsuarioEntrada(Email, "Errada@2026")));

        Assert.Equal(MensagemGenerica, erro.Message);
    }

    [Fact]
    public async Task Usuario_inativo_com_senha_certa_deve_ser_avisado_que_a_conta_esta_inativa()
    {
        UsuarioCadastrado().Inativar(new DateTime(2026, 12, 1));

        var erro = await Assert.ThrowsAsync<AutenticacaoRecusadaException>(
            () => CriarCasoDeUso().ExecutarAsync(new AutenticarUsuarioEntrada(Email, Senha)));

        Assert.Equal("Sua conta está inativa. Solicite a reativação.", erro.Message);
    }

    [Fact]
    public async Task Usuario_inativo_com_senha_errada_deve_receber_a_mensagem_generica()
    {
        UsuarioCadastrado().Inativar(new DateTime(2026, 12, 1));

        var erro = await Assert.ThrowsAsync<AutenticacaoRecusadaException>(
            () => CriarCasoDeUso().ExecutarAsync(new AutenticarUsuarioEntrada(Email, "Errada@2026")));

        // Não revela que o e-mail existe nem que a conta está inativa.
        Assert.Equal(MensagemGenerica, erro.Message);
    }
}
