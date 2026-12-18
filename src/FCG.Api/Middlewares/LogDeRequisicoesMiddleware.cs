using System.Diagnostics;

namespace FCG.Api.Middlewares;

/// <summary>
/// Log estruturado de cada requisição: método, caminho, status e duração viram campos separados
/// (dá para filtrar, por exemplo, todas as respostas 403), e não só uma frase solta.
/// </summary>
public class LogDeRequisicoesMiddleware
{
    private readonly RequestDelegate _proximo;
    private readonly ILogger<LogDeRequisicoesMiddleware> _logger;

    public LogDeRequisicoesMiddleware(RequestDelegate proximo, ILogger<LogDeRequisicoesMiddleware> logger)
    {
        _proximo = proximo;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        var cronometro = Stopwatch.StartNew();
        await _proximo(contexto);
        cronometro.Stop();

        _logger.LogInformation("HTTP {Metodo} {Caminho} respondeu {StatusCode} em {DuracaoMs} ms",
            contexto.Request.Method, contexto.Request.Path, contexto.Response.StatusCode, cronometro.ElapsedMilliseconds);
    }
}
