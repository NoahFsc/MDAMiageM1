namespace MDADomain.Exceptions.DocumentExceptions;

[Serializable]
public class UnauthorizedDocumentAccessException : Exception
{
    public UnauthorizedDocumentAccessException() : base("Accès non autorisé à ce document.") { }
    public UnauthorizedDocumentAccessException(string message) : base(message) { }
    public UnauthorizedDocumentAccessException(string message, Exception inner) : base(message, inner) { }
}
