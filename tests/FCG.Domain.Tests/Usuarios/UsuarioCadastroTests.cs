using FCG.Domain.Comum;
using FCG.Domain.Usuarios;

namespace FCG.Domain.Tests.Usuarios;

/// <summary>
/// Testes do cadastro de usuário (agregado Usuário), escritos ANTES da implementação (TDD).
/// Cada teste representa uma regra definida no Event Storming do Fluxo 1.
/// </summary>
public class UsuarioCadastroTests
{
    private const string NomeValido = "Tony";
    private const string EmailValido = "tony@fiap.com.br";
    private const string SenhaValida = "Fiap@2026";

    // ---------- Caminho feliz ----------

    [Fact]
    public void Cadastrar_usuario_com_dados_validos_deve_ser_aceito()
    {
        var usuario = Usuario.Cadastrar(NomeValido, EmailValido, SenhaValida);

        Assert.Equal(NomeValido, usuario.Nome);
        Assert.Equal(EmailValido, usuario.Email);
    }

    [Fact]
    public void Usuario_cadastrado_deve_comecar_com_perfil_Usuario()
    {
        var usuario = Usuario.Cadastrar(NomeValido, EmailValido, SenhaValida);

        Assert.Equal(Perfil.Usuario, usuario.Perfil);
    }

    // ---------- Regra: senha forte (8+ caracteres, letras, números e caracteres especiais) ----------

    [Theory]
    [InlineData("Fia@202")]   // menos de 8 caracteres
    [InlineData("Fiap@abc")]  // sem número
    [InlineData("2026@123")]  // sem letra
    [InlineData("Tfsa2026")]  // sem caractere especial
    public void Cadastrar_usuario_com_senha_fraca_deve_ser_recusado(string senhaFraca)
    {
        Assert.Throws<RegraDeNegocioException>(
            () => Usuario.Cadastrar(NomeValido, EmailValido, senhaFraca));
    }

    // ---------- Regra: e-mail em formato válido ----------

    [Theory]
    [InlineData("")]                  // vazio
    [InlineData("tonyfsagmail.com")]  // sem @
    public void Cadastrar_usuario_com_email_invalido_deve_ser_recusado(string emailInvalido)
    {
        Assert.Throws<RegraDeNegocioException>(
            () => Usuario.Cadastrar(NomeValido, emailInvalido, SenhaValida));
    }
}
