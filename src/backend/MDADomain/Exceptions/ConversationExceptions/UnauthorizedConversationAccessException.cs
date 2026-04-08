namespace MDADomain.Exceptions.ConversationExceptions;

[Serializable]
public class UnauthorizedConversationAccessException : Exception
{
    public UnauthorizedConversationAccessException() : base("Vous n'êtes pas autorisé à accéder à cette conversation.") { }
    public UnauthorizedConversationAccessException(string message) : base(message) { }
    public UnauthorizedConversationAccessException(string message, Exception inner) : base(message, inner) { }
}
