using FCG.Application.Comum;
using FCG.Application.Tests.Promocoes;
using FCG.Application.Usuarios;
using FCG.Domain.Bibliotecas;
using FCG.Domain.Comum;
using FCG.Domain.Usuarios;

namespace FCG.Application.Tests.Usuarios;

/// <summary>
/// Testes das operações do Administrador, escritos ANTES da implementação (TDD).
/// Regras definidas pelo grupo:
///  - o admin não pode inativar a si mesmo (isso sozinho garante que o sistema nunca fica sem admin)
///  - reativar só até 6 meses de inatividade; excluir só depois de 6 meses (regras do domínio)
///  - excluir remove o usuário E a biblioteca (LGPD: a retenção acontece durante os 6 meses de inatividade)
/// Só o Administrador chega aqui: quem barra o Usuário é a API ([Authorize]).
/// </summary>
public class AdministrarUsuariosTests
{
    private static readonly DateOnly Hoje = new(2026, 12, 18);
    private static readonly DateTime InativadoHaUmMes = new(2026, 11, 18);
    private static readonly DateTime InativadoHaSeteMeses = new(2026, 5, 18);

    private readonly UsuarioRepositorioFalso _usuarios = new();
    private readonly BibliotecaRepositorioFalso _bibliotecas = new();
    private readonly UnidadeDeTrabalhoFalsa _unidadeDeTrabalho = new();
    private readonly Usuario _admin;

    public AdministrarUsuariosTests()
    {
        _admin = NovoUsuario("Ana", "ana@fcg.com.br");
        _admin.Promover();
    }

    private AdministrarUsuariosCasoDeUso CriarCasoDeUso() =>
        new(_usuarios, _bibliotecas, _unidadeDeTrabalho, new RelogioFalso(Hoje));

    private Usuario NovoUsuario(string nome, string email)
    {
        var usuario = Usuario.Cadastrar(nome, email, "Fiap@2026", new HasherDeSenhaFalso());
        _usuarios.Existentes.Add(usuario);
        return usuario;
    }

    private Usuario NovoInativo(string nome, string email, DateTime inativadoEm)
    {
        var usuario = NovoUsuario(nome, email);
        usuario.Inativar(inativadoEm);
        return usuario;
    }

    // 1
    [Fact]
    public async Task Promover_usuario_ativo_deve_torna_lo_administrador()
    {
        var tony = NovoUsuario("Tony", "tony@fiap.com.br");

        await CriarCasoDeUso().PromoverAsync(tony.Id);

        Assert.Equal(Perfil.Administrador, tony.Perfil);
        Assert.Equal(1, _unidadeDeTrabalho.VezesSalvo);
    }

    // 2
    [Fact]
    public async Task Promover_usuario_inexistente_deve_ser_recusado_com_nao_encontrado()
    {
        var erro = await Assert.ThrowsAsync<RecursoNaoEncontradoException>(
            () => CriarCasoDeUso().PromoverAsync(Guid.NewGuid()));

        Assert.Equal("Usuário não encontrado.", erro.Message);
        Assert.Equal(0, _unidadeDeTrabalho.VezesSalvo);
    }

    // 3
    [Fact]
    public async Task Inativar_outro_usuario_deve_deixa_lo_inativo()
    {
        var tony = NovoUsuario("Tony", "tony@fiap.com.br");

        await CriarCasoDeUso().InativarAsync(_admin.Id, tony.Id);

        Assert.Equal(Situacao.Inativo, tony.Situacao);
        Assert.Equal(1, _unidadeDeTrabalho.VezesSalvo);
    }

    // 4
    [Fact]
    public async Task Admin_inativar_a_si_mesmo_deve_ser_recusado()
    {
        var erro = await Assert.ThrowsAsync<RegraDeNegocioException>(
            () => CriarCasoDeUso().InativarAsync(_admin.Id, _admin.Id));

        Assert.Equal("Você não pode inativar a sua própria conta.", erro.Message);
        Assert.Equal(Situacao.Ativo, _admin.Situacao);
        Assert.Equal(0, _unidadeDeTrabalho.VezesSalvo);
    }

    // 5
    [Fact]
    public async Task Reativar_usuario_inativo_ha_menos_de_6_meses_deve_deixa_lo_ativo()
    {
        var tony = NovoInativo("Tony", "tony@fiap.com.br", InativadoHaUmMes);

        await CriarCasoDeUso().ReativarAsync(tony.Id);

        Assert.Equal(Situacao.Ativo, tony.Situacao);
        Assert.Equal(1, _unidadeDeTrabalho.VezesSalvo);
    }

    // 6
    [Fact]
    public async Task Reativar_usuario_inativo_ha_mais_de_6_meses_deve_ser_recusado()
    {
        var tony = NovoInativo("Tony", "tony@fiap.com.br", InativadoHaSeteMeses);

        await Assert.ThrowsAsync<RegraDeNegocioException>(() => CriarCasoDeUso().ReativarAsync(tony.Id));

        Assert.Equal(Situacao.Inativo, tony.Situacao);
        Assert.Equal(0, _unidadeDeTrabalho.VezesSalvo);
    }

    // 7
    [Fact]
    public async Task Excluir_usuario_inativo_ha_mais_de_6_meses_deve_remover_o_usuario_e_a_biblioteca()
    {
        var tony = NovoInativo("Tony", "tony@fiap.com.br", InativadoHaSeteMeses);
        var biblioteca = Biblioteca.Criar(tony.Id);
        _bibliotecas.Existentes.Add(biblioteca);

        await CriarCasoDeUso().ExcluirAsync(tony.Id);

        Assert.Same(tony, Assert.Single(_usuarios.Removidos));
        Assert.Same(biblioteca, Assert.Single(_bibliotecas.Removidas));
        Assert.Equal(1, _unidadeDeTrabalho.VezesSalvo);
    }

    // 8
    [Fact]
    public async Task Excluir_usuario_inativo_ha_menos_de_6_meses_deve_ser_recusado_e_nada_e_removido()
    {
        var tony = NovoInativo("Tony", "tony@fiap.com.br", InativadoHaUmMes);
        _bibliotecas.Existentes.Add(Biblioteca.Criar(tony.Id));

        await Assert.ThrowsAsync<RegraDeNegocioException>(() => CriarCasoDeUso().ExcluirAsync(tony.Id));

        Assert.Empty(_usuarios.Removidos);
        Assert.Empty(_bibliotecas.Removidas);
        Assert.Equal(0, _unidadeDeTrabalho.VezesSalvo);
    }

    // 9
    [Fact]
    public async Task Usuarios_inativos_deve_listar_so_os_inativos_com_a_data_em_que_podem_ser_excluidos()
    {
        NovoUsuario("Tony", "tony@fiap.com.br");
        var maria = NovoInativo("Maria", "maria@fiap.com.br", InativadoHaUmMes);
        var joao = NovoInativo("João", "joao@fiap.com.br", InativadoHaSeteMeses);

        var inativos = await new ListarUsuariosInativosCasoDeUso(_usuarios).ExecutarAsync();

        Assert.Collection(inativos,
            item =>
            {
                Assert.Equal(joao.Id, item.Id);
                Assert.Equal(new DateOnly(2026, 5, 18), item.InativadoEm);
                Assert.Equal(new DateOnly(2026, 11, 18), item.PodeExcluirAPartirDe);
            },
            item =>
            {
                Assert.Equal(maria.Id, item.Id);
                Assert.Equal("Maria", item.Nome);
                Assert.Equal("maria@fiap.com.br", item.Email);
                Assert.Equal(new DateOnly(2027, 5, 18), item.PodeExcluirAPartirDe);
            });
    }
}
