namespace Biblioteca.Domain.Exceptions;

/// <summary>
/// Lançada pela camada de serviço quando uma regra de negócio é violada.
/// </summary>
public class RegraNegocioException : Exception
{
    public RegraNegocioException(string mensagem) : base(mensagem)
    {
    }
}
