using FCG.Application.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FCG.Api.Controllers;

/// <summary>Conta: cadastro e login. As duas portas são públicas (é aqui que se recebe o crachá).</summary>
[ApiController]
[Route("api/usuarios")]
[AllowAnonymous]
public class UsuariosController : ControllerBase
{
    /// <summary>Cria a conta (perfil Usuário) e a biblioteca vazia.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Cadastrar(CadastrarUsuarioEntrada entrada, [FromServices] CadastrarUsuarioCasoDeUso casoDeUso)
    {
        var id = await casoDeUso.ExecutarAsync(entrada);
        return Created($"/api/usuarios/{id}", new { id });
    }

    /// <summary>Confere e-mail e senha e devolve o token JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(AutenticarUsuarioEntrada entrada, [FromServices] AutenticarUsuarioCasoDeUso casoDeUso) =>
        Ok(new { token = await casoDeUso.ExecutarAsync(entrada) });
}
