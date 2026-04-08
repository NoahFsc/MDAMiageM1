namespace MDADomain.Exceptions.DocumentExceptions;

[Serializable]
public class DocumentNotFoundException : Exception
{
    public DocumentNotFoundException() : base("Document introuvable.") { }
    public DocumentNotFoundException(string message) : base(message) { }
    public DocumentNotFoundException(string message, Exception inner) : base(message, inner) { }
}
