using FCG.Api.Seguranca;
using FCG.Application.Jogos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FCG.Api.Controllers;

/// <summary>Loja: o Catálogo (vitrine aberta) e o cadastro de jogos (só Administrador).</summary>
[ApiController]
[Route("api/jogos")]
public class JogosController : ControllerBase
{
    /// <summary>Catálogo de Jogos: aberto a todos, com o preço final quando há promoção vigente.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<ItemCatalogo>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Catalogo([FromServices] ConsultarCatalogoCasoDeUso casoDeUso) =>
        Ok(await casoDeUso.ExecutarAsync());

    /// <summary>Cadastra um jogo na Loja.</summary>
    [HttpPost]
    [Authorize(Roles = Perfis.Administrador)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Cadastrar(CadastrarJogoEntrada entrada, [FromServices] CadastrarJogoCasoDeUso casoDeUso)
    {
        var id = await casoDeUso.ExecutarAsync(entrada);
        return Created($"/api/jogos/{id}", new { id });
    }
}
