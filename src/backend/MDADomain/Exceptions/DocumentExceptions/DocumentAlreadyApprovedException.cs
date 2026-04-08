namespace MDADomain.Exceptions.DocumentExceptions;

[Serializable]
public class DocumentAlreadyApprovedException : Exception
{
    public DocumentAlreadyApprovedException() : base("Ce document est déjà approuvé.") { }
    public DocumentAlreadyApprovedException(string message) : base(message) { }
    public DocumentAlreadyApprovedException(string message, Exception inner) : base(message, inner) { }
}
