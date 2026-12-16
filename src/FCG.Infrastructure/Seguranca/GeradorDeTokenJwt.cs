using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FCG.Application.Abstracoes;
using FCG.Domain.Usuarios;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FCG.Infrastructure.Seguranca;

/// <summary>Configuração do JWT. A Chave é secreta: fica nos User Secrets, nunca no Git.</summary>
public class JwtOptions
{
    public const string Secao = "Jwt";

    public string Chave { get; set; } = string.Empty;
    public string Emissor { get; set; } = string.Empty;
    public string Audiencia { get; set; } = string.Empty;
    public int ExpiracaoEmMinutos { get; set; } = 60;
}

/// <summary>
/// A "lâmpada" do soquete IGeradorDeToken: monta o JWT assinado com HMAC-SHA256.
/// Se um dia o login mudar (ex.: Entrar com Google), só esta classe muda.
/// </summary>
public class GeradorDeTokenJwt : IGeradorDeToken
{
    // HMAC-SHA256 exige chave de pelo menos 256 bits (32 bytes).
    private const int TamanhoMinimoChave = 32;

    private readonly JwtOptions _opcoes;

    public GeradorDeTokenJwt(IOptions<JwtOptions> opcoes) => _opcoes = opcoes.Value;

    public string Gerar(Usuario usuario)
    {
        var bytesDaChave = Encoding.UTF8.GetBytes(_opcoes.Chave ?? string.Empty);
        if (bytesDaChave.Length < TamanhoMinimoChave)
            throw new InvalidOperationException(
                $"A chave do JWT precisa ter pelo menos {TamanhoMinimoChave} caracteres. Configure {JwtOptions.Secao}:Chave nos User Secrets.");

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
            new Claim(JwtRegisteredClaimNames.Name, usuario.Nome),
            new Claim("role", usuario.Perfil.ToString())
        };

        var credenciais = new SigningCredentials(new SymmetricSecurityKey(bytesDaChave), SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _opcoes.Emissor,
            audience: _opcoes.Audiencia,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_opcoes.ExpiracaoEmMinutos),
            signingCredentials: credenciais);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
