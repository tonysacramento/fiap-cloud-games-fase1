using FCG.Application.Usuarios;
using FCG.Domain.Comum;

namespace FCG.Application.Tests.Usuarios;

/// <summary>
/// Testes do caso de uso "Cadastrar Usuário", escritos ANTES da implementação (TDD).
/// Roteiro definido pelo grupo:
///  1. perguntar ao banco se o e-mail já existe  → se sim: Cadastro Recusado
///  2. usar a receita Usuario.Cadastrar          → confere senha forte e formato do e-mail
///  3. criar também a Biblioteca do usuário, vazia (ele já pode adquirir jogos)
///  4. salvar tudo no banco                       → Usuário Cadastrado
/// </summary>
public class CadastrarUsuarioTests
{
    private readonly UsuarioRepositorioFalso _usuarios = new();
    private readonly BibliotecaRepositorioFalso _bibliotecas = new();
    private readonly UnidadeDeTrabalhoFalsa _unidadeDeTrabalho = new();

    private CadastrarUsuarioCasoDeUso CriarCasoDeUso() =>
        new(_usuarios, _bibliotecas, _unidadeDeTrabalho, new HasherDeSenhaFalso());

    [Fact]
    public async Task Cadastrar_com_email_novo_deve_salvar_o_usuario_e_uma_biblioteca_vazia()
    {
        var usuarioId = await CriarCasoDeUso().ExecutarAsync(
            new CadastrarUsuarioEntrada("Tony", "tony@fiap.com.br", "Fiap@2026"));

        var usuario = Assert.Single(_usuarios.Adicionados);
        Assert.Equal(usuarioId, usuario.Id);

        var biblioteca = Assert.Single(_bibliotecas.Adicionadas);
        Assert.Equal(usuarioId, biblioteca.UsuarioId);
        Assert.Empty(biblioteca.Itens);

        Assert.Equal(1, _unidadeDeTrabalho.VezesSalvo);
    }

    [Fact]
    public async Task Cadastrar_com_email_ja_usado_deve_ser_recusado_e_nada_e_salvo()
    {
        _usuarios.EmailsExistentes.Add("tony@fiap.com.br");

        var erro = await Assert.ThrowsAsync<RegraDeNegocioException>(() => CriarCasoDeUso().ExecutarAsync(
            new CadastrarUsuarioEntrada("Tony", "tony@fiap.com.br", "Fiap@2026")));

        Assert.Equal("Este e-mail já está cadastrado.", erro.Message);
        Assert.Empty(_usuarios.Adicionados);
        Assert.Empty(_bibliotecas.Adicionadas);
        Assert.Equal(0, _unidadeDeTrabalho.VezesSalvo);
    }

    [Fact]
    public async Task Cadastrar_com_senha_fraca_deve_ser_recusado_e_nada_e_salvo()
    {
        await Assert.ThrowsAsync<RegraDeNegocioException>(() => CriarCasoDeUso().ExecutarAsync(
            new CadastrarUsuarioEntrada("Tony", "tony@fiap.com.br", "123")));

        Assert.Empty(_usuarios.Adicionados);
        Assert.Empty(_bibliotecas.Adicionadas);
        Assert.Equal(0, _unidadeDeTrabalho.VezesSalvo);
    }
}
