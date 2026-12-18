using FCG.Api.Seguranca;
using FCG.Application.Promocoes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FCG.Api.Controllers;

[ApiController]
[Route("api/promocoes")]
[Authorize(Roles = Perfis.Administrador)]
public class PromocoesController : ControllerBase
{
    /// <summary>Cria uma promoção para um jogo (sem datas sobrepostas no mesmo jogo).</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Criar(CriarPromocaoEntrada entrada, [FromServices] CriarPromocaoCasoDeUso casoDeUso)
    {
        var id = await casoDeUso.ExecutarAsync(entrada);
        return Created($"/api/promocoes/{id}", new { id });
    }
}
