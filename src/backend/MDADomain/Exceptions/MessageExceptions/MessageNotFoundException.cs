namespace MDADomain.Exceptions.MessageExceptions;

[Serializable]
public class MessageNotFoundException : Exception
{
    public MessageNotFoundException() : base("Message introuvable.") { }
    public MessageNotFoundException(string message) : base(message) { }
    public MessageNotFoundException(string message, Exception inner) : base(message, inner) { }
}
