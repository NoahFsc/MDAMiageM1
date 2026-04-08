namespace MDADomain.Exceptions.DocumentExceptions;

[Serializable]
public class DocumentAlreadyRejectedException : Exception
{
    public DocumentAlreadyRejectedException() : base("Ce document est déjà rejeté.") { }
    public DocumentAlreadyRejectedException(string message) : base(message) { }
    public DocumentAlreadyRejectedException(string message, Exception inner) : base(message, inner) { }
}
