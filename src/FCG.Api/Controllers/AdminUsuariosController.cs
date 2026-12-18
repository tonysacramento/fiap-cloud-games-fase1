using FCG.Api.Seguranca;
using FCG.Application.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FCG.Api.Controllers;

/// <summary>Gestão de usuários: só o Administrador.</summary>
[ApiController]
[Route("api/admin/usuarios")]
[Authorize(Roles = Perfis.Administrador)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class AdminUsuariosController : ControllerBase
{
    private readonly AdministrarUsuariosCasoDeUso _casoDeUso;

    public AdminUsuariosController(AdministrarUsuariosCasoDeUso casoDeUso) => _casoDeUso = casoDeUso;

    /// <summary>Usuários Inativos: de onde o admin escolhe quem excluir.</summary>
    [HttpGet("inativos")]
    [ProducesResponseType(typeof(IReadOnlyList<UsuarioInativo>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Inativos([FromServices] ListarUsuariosInativosCasoDeUso listar) =>
        Ok(await listar.ExecutarAsync());

    [HttpPost("{id:guid}/promover")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Promover(Guid id)
    {
        await _casoDeUso.PromoverAsync(id);
        return NoContent();
    }

    [HttpPost("{id:guid}/inativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Inativar(Guid id)
    {
        await _casoDeUso.InativarAsync(User.ObterUsuarioId(), id);
        return NoContent();
    }

    [HttpPost("{id:guid}/reativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reativar(Guid id)
    {
        await _casoDeUso.ReativarAsync(id);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(Guid id)
    {
        await _casoDeUso.ExcluirAsync(id);
        return NoContent();
    }
}
