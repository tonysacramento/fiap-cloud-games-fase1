using FCG.Domain.Comum;
using FCG.Domain.Usuarios;

namespace FCG.Domain.Tests.Usuarios;

/// <summary>
/// Testes dos comandos "Reativar Usuário" e "Excluir Usuário", escritos ANTES da implementação (TDD).
/// Regras:
///  - Reativar: só se inativo há MENOS de 6 meses.
///  - Excluir: só se inativo há 6 meses OU MAIS.
///  - Fronteira (decisão do grupo): no dia exato dos 6 meses, já não reativa e já pode excluir.
/// </summary>
public class UsuarioReativarExcluirTests
{
    private static readonly DateTime DataInativacao = new(2027, 1, 1);
    private static readonly DateTime TresMesesDepois = new(2027, 4, 1);
    private static readonly DateTime ExatamenteSeisMesesDepois = new(2027, 7, 1);
    private static readonly DateTime SeteMesesDepois = new(2027, 8, 1);

    private static Usuario NovoUsuarioAtivo() =>
        Usuario.Cadastrar("Tony", "tony@fiap.com.br", "Fiap@2026", new HasherDeSenhaFalso());

    private static Usuario NovoUsuarioInativo()
    {
        var usuario = NovoUsuarioAtivo();
        usuario.Inativar(DataInativacao);
        return usuario;
    }

    // ---------- Reativar Usuário ----------

    [Fact]
    public void Reativar_usuario_inativo_ha_3_meses_deve_deixa_lo_ativo()
    {
        var usuario = NovoUsuarioInativo();

        usuario.Reativar(TresMesesDepois);

        Assert.Equal(Situacao.Ativo, usuario.Situacao);
        Assert.Null(usuario.DataInativacao);
    }

    [Fact]
    public void Reativar_usuario_inativo_ha_7_meses_deve_ser_recusado()
    {
        var usuario = NovoUsuarioInativo();

        Assert.Throws<RegraDeNegocioException>(() => usuario.Reativar(SeteMesesDepois));
    }

    [Fact]
    public void Reativar_usuario_inativo_ha_exatamente_6_meses_deve_ser_recusado()
    {
        var usuario = NovoUsuarioInativo();

        Assert.Throws<RegraDeNegocioException>(() => usuario.Reativar(ExatamenteSeisMesesDepois));
    }

    [Fact]
    public void Reativar_usuario_que_esta_ativo_deve_ser_recusado()
    {
        var usuario = NovoUsuarioAtivo();

        Assert.Throws<RegraDeNegocioException>(() => usuario.Reativar(TresMesesDepois));
    }

    // ---------- Excluir Usuário ----------

    [Fact]
    public void Excluir_usuario_inativo_ha_7_meses_deve_ser_aceito()
    {
        var usuario = NovoUsuarioInativo();

        var erro = Record.Exception(() => usuario.ValidarExclusao(SeteMesesDepois));

        Assert.Null(erro);
    }

    [Fact]
    public void Excluir_usuario_inativo_ha_exatamente_6_meses_deve_ser_aceito()
    {
        var usuario = NovoUsuarioInativo();

        var erro = Record.Exception(() => usuario.ValidarExclusao(ExatamenteSeisMesesDepois));

        Assert.Null(erro);
    }

    [Fact]
    public void Excluir_usuario_inativo_ha_3_meses_deve_ser_recusado()
    {
        var usuario = NovoUsuarioInativo();

        Assert.Throws<RegraDeNegocioException>(() => usuario.ValidarExclusao(TresMesesDepois));
    }

    [Fact]
    public void Excluir_usuario_ativo_deve_ser_recusado()
    {
        var usuario = NovoUsuarioAtivo();

        Assert.Throws<RegraDeNegocioException>(() => usuario.ValidarExclusao(SeteMesesDepois));
    }
}
