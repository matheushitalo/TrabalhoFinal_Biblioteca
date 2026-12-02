namespace Biblioteca.Domain.Exceptions;

/// <summary>
/// Lançada quando um registro procurado pelo Id não existe.
/// </summary>
public class EntidadeNaoEncontradaException : Exception
{
    public EntidadeNaoEncontradaException(string mensagem) : base(mensagem)
    {
    }
}
