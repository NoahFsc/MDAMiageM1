namespace MDADomain.Exceptions.MessageExceptions;

[Serializable]
public class EmptyMessageContentException : Exception
{
    public EmptyMessageContentException() : base("Le contenu du message ne peut pas être vide.") { }
    public EmptyMessageContentException(string message) : base(message) { }
    public EmptyMessageContentException(string message, Exception inner) : base(message, inner) { }
}
