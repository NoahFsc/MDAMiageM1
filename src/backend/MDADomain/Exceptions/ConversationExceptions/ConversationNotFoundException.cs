namespace MDADomain.Exceptions.ConversationExceptions;

[Serializable]
public class ConversationNotFoundException : Exception
{
    public ConversationNotFoundException() : base("Conversation introuvable.") { }
    public ConversationNotFoundException(string message) : base(message) { }
    public ConversationNotFoundException(string message, Exception inner) : base(message, inner) { }
}
