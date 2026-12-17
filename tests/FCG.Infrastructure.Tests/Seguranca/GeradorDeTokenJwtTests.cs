using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FCG.Domain.Usuarios;
using FCG.Infrastructure.Seguranca;
using Microsoft.Extensions.Options;

namespace FCG.Infrastructure.Tests.Seguranca;

/// <summary>Testes do gerador de token JWT, escritos ANTES da implementação (TDD).</summary>
public class GeradorDeTokenJwtTests
{
    private static readonly JwtOptions Opcoes = new()
    {
        Chave = "chave-de-teste-com-mais-de-32-caracteres-123",
        Emissor = "FCG.Api",
        Audiencia = "FCG.Clientes",
        ExpiracaoEmMinutos = 60
    };

    private static Usuario NovoUsuario() =>
        Usuario.Cadastrar("Tony", "tony@fiap.com.br", "Fiap@2026", new HasherDeSenhaPbkdf2());

    private static JwtSecurityToken Ler(string token) => new JwtSecurityTokenHandler().ReadJwtToken(token);

    [Fact]
    public void Token_deve_identificar_o_usuario_e_o_perfil()
    {
        var usuario = NovoUsuario();

        var token = Ler(new GeradorDeTokenJwt(Options.Create(Opcoes)).Gerar(usuario));

        Assert.Equal(usuario.Id.ToString(), token.Subject);
        Assert.Contains(token.Claims, c => c.Type == "email" && c.Value == "tony@fiap.com.br");
        Assert.Contains(token.Claims, c => c.Type == "role" && c.Value == "Usuario");
    }

    [Fact]
    public void Token_de_administrador_deve_ter_o_perfil_Administrador()
    {
        var usuario = NovoUsuario();
        usuario.Promover();

        var token = Ler(new GeradorDeTokenJwt(Options.Create(Opcoes)).Gerar(usuario));

        Assert.Contains(token.Claims, c => c.Type == "role" && c.Value == "Administrador");
    }

    [Fact]
    public void Token_deve_expirar_no_tempo_configurado()
    {
        var antes = DateTime.UtcNow;

        var token = Ler(new GeradorDeTokenJwt(Options.Create(Opcoes)).Gerar(NovoUsuario()));

        Assert.InRange(token.ValidTo, antes.AddMinutes(59), antes.AddMinutes(61));
        Assert.Equal("FCG.Api", token.Issuer);
        Assert.Contains("FCG.Clientes", token.Audiences);
    }

    [Fact]
    public void Chave_curta_demais_deve_ser_recusada()
    {
        var fraca = new JwtOptions { Chave = "curta", Emissor = "FCG.Api", Audiencia = "FCG.Clientes", ExpiracaoEmMinutos = 60 };

        Assert.Throws<InvalidOperationException>(() => new GeradorDeTokenJwt(Options.Create(fraca)).Gerar(NovoUsuario()));
    }
}
