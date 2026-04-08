namespace MDADomain.Exceptions.ConversationExceptions;

[Serializable]
public class SelfConversationException : Exception
{
    public SelfConversationException() : base("Un utilisateur ne peut pas créer une conversation avec lui-même.") { }
    public SelfConversationException(string message) : base(message) { }
    public SelfConversationException(string message, Exception inner) : base(message, inner) { }
}
