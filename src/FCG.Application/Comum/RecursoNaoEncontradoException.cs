namespace FCG.Application.Comum;

/// <summary>
/// O pedido aponta para algo que não existe (ex.: o Id de um jogo que não está na loja).
/// Na API vira a resposta HTTP 404, e não 400: não é regra quebrada, é recurso inexistente.
/// </summary>
public class RecursoNaoEncontradoException : Exception
{
    public RecursoNaoEncontradoException(string mensagem) : base(mensagem) { }
}
