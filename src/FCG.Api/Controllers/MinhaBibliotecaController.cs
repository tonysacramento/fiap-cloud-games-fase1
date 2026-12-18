using FCG.Api.Seguranca;
using FCG.Application.Bibliotecas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FCG.Api.Controllers;

public record AdquirirJogoRequisicao(Guid JogoId);

/// <summary>A biblioteca de quem está logado (Usuário ou Administrador). O "quem" vem do token.</summary>
[ApiController]
[Route("api/minha-biblioteca")]
[Authorize]
public class MinhaBibliotecaController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<JogoDaBiblioteca>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Consultar([FromServices] ConsultarMinhaBibliotecaCasoDeUso casoDeUso) =>
        Ok(await casoDeUso.ExecutarAsync(User.ObterUsuarioId()));

    /// <summary>Adquire um jogo da Loja (Fase 1: sem pagamento).</summary>
    [HttpPost("jogos")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Adquirir(AdquirirJogoRequisicao requisicao, [FromServices] AdquirirJogoCasoDeUso casoDeUso)
    {
        await casoDeUso.ExecutarAsync(new AdquirirJogoEntrada(User.ObterUsuarioId(), requisicao.JogoId));
        return NoContent();
    }
}
