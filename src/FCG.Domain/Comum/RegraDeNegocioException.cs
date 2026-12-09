namespace FCG.Domain.Comum;

/// <summary>
/// Lançada quando uma regra de negócio do domínio é violada.
/// Ex.: senha fraca ou e-mail inválido no cadastro (evento "Cadastro Recusado").
/// </summary>
public class RegraDeNegocioException : Exception
{
    public RegraDeNegocioException(string mensagem) : base(mensagem) { }
}
