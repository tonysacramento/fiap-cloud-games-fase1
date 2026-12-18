using FCG.Application.Comum;
using FCG.Domain.Comum;
using Microsoft.AspNetCore.Mvc;

namespace FCG.Api.Middlewares;

/// <summary>
/// Transforma as exceções em respostas HTTP amigáveis (ProblemDetails):
///   RegraDeNegocioException        → 400 (o pedido quebra uma regra)
///   AutenticacaoRecusadaException  → 401 (login recusado)
///   RecursoNaoEncontradoException  → 404 (aponta para algo que não existe)
///   qualquer outra                 → 500 com mensagem genérica; o detalhe vai só para o log
/// 401 sem token e 403 sem permissão são respondidos antes, pelo próprio [Authorize].
/// </summary>
public class TratamentoDeErrosMiddleware
{
    private readonly RequestDelegate _proximo;
    private readonly ILogger<TratamentoDeErrosMiddleware> _logger;

    public TratamentoDeErrosMiddleware(RequestDelegate proximo, ILogger<TratamentoDeErrosMiddleware> logger)
    {
        _proximo = proximo;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await _proximo(contexto);
        }
        catch (RegraDeNegocioException erro)
        {
            _logger.LogWarning("Regra de negócio recusou {Metodo} {Caminho}: {Motivo}",
                contexto.Request.Method, contexto.Request.Path, erro.Message);
            await ResponderAsync(contexto, StatusCodes.Status400BadRequest, "Pedido recusado", erro.Message);
        }
        catch (AutenticacaoRecusadaException erro)
        {
            // Não registra o e-mail digitado: evita guardar dados pessoais no log.
            _logger.LogWarning("Autenticação recusada em {Caminho}", contexto.Request.Path);
            await ResponderAsync(contexto, StatusCodes.Status401Unauthorized, "Não autenticado", erro.Message);
        }
        catch (RecursoNaoEncontradoException erro)
        {
            _logger.LogInformation("Recurso não encontrado em {Metodo} {Caminho}: {Motivo}",
                contexto.Request.Method, contexto.Request.Path, erro.Message);
            await ResponderAsync(contexto, StatusCodes.Status404NotFound, "Não encontrado", erro.Message);
        }
        catch (Exception erro)
        {
            // O detalhe técnico (pilha de chamadas) fica só no log; o cliente recebe uma mensagem genérica.
            _logger.LogError(erro, "Erro inesperado em {Metodo} {Caminho}",
                contexto.Request.Method, contexto.Request.Path);
            await ResponderAsync(contexto, StatusCodes.Status500InternalServerError,
                "Erro interno", "Ocorreu um erro inesperado. Tente novamente mais tarde.");
        }
    }

    private static Task ResponderAsync(HttpContext contexto, int status, string titulo, string detalhe)
    {
        contexto.Response.StatusCode = status;
        return contexto.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = status, Title = titulo, Detail = detalhe },
            options: null,
            contentType: "application/problem+json");
    }
}
