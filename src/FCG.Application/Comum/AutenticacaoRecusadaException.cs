namespace FCG.Application.Comum;

/// <summary>
/// Evento "Autenticação Recusada". Separada da RegraDeNegocioException porque, na API,
/// vira a resposta HTTP 401 (não autenticado) em vez de 400.
/// </summary>
public class AutenticacaoRecusadaException : Exception
{
    public AutenticacaoRecusadaException(string mensagem) : base(mensagem) { }
}
