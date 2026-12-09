using FCG.Domain.Comum;
using FCG.Domain.Usuarios;

namespace FCG.Domain.Tests.Usuarios;

/// <summary>
/// Testes dos comandos "Promover Usuário a Administrador" e "Inativar Usuário",
/// escritos ANTES da implementação (TDD).
/// </summary>
public class UsuarioPromoverInativarTests
{
    private static readonly DateTime Hoje = new(2026, 12, 9);

    private static Usuario NovoUsuarioAtivo() =>
        Usuario.Cadastrar("Tony", "tony@fiap.com.br", "Fiap@2026", new HasherDeSenhaFalso());

    // ---------- Situação inicial ----------

    [Fact]
    public void Usuario_cadastrado_deve_comecar_ativo()
    {
        var usuario = NovoUsuarioAtivo();

        Assert.Equal(Situacao.Ativo, usuario.Situacao);
    }

    // ---------- Promover Usuário a Administrador ----------

    [Fact]
    public void Promover_usuario_ativo_deve_mudar_o_perfil_para_Administrador()
    {
        var usuario = NovoUsuarioAtivo();

        usuario.Promover();

        Assert.Equal(Perfil.Administrador, usuario.Perfil);
    }

    [Fact]
    public void Promover_usuario_inativo_deve_ser_recusado()
    {
        var usuario = NovoUsuarioAtivo();
        usuario.Inativar(Hoje);

        Assert.Throws<RegraDeNegocioException>(() => usuario.Promover());
    }

    // ---------- Inativar Usuário ----------

    [Fact]
    public void Inativar_usuario_ativo_deve_deixa_lo_inativo()
    {
        var usuario = NovoUsuarioAtivo();

        usuario.Inativar(Hoje);

        Assert.Equal(Situacao.Inativo, usuario.Situacao);
        Assert.Equal(Hoje, usuario.DataInativacao);
    }

    [Fact]
    public void Inativar_usuario_ja_inativo_deve_ser_recusado()
    {
        var usuario = NovoUsuarioAtivo();
        usuario.Inativar(Hoje); // primeira inativação: dá certo

        // segunda inativação: o usuário JÁ está inativo, então deve ser recusada
        Assert.Throws<RegraDeNegocioException>(() => usuario.Inativar(Hoje));
    }
}
