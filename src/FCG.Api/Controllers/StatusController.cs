using Microsoft.AspNetCore.Mvc;

namespace FCG.Api.Controllers;

/// <summary>
/// Endpoint simples para confirmar que a API está no ar.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class StatusController : ControllerBase
{
    [HttpGet]
    public IActionResult Obter() => Ok(new { servico = "FIAP Cloud Games", status = "no ar" });
}
