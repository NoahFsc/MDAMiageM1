namespace MDADomain.Exceptions.MessageExceptions;

[Serializable]
public class SenderNotInConversationException : Exception
{
    public SenderNotInConversationException() : base("L'expéditeur ne fait pas partie de cette conversation.") { }
    public SenderNotInConversationException(string message) : base(message) { }
    public SenderNotInConversationException(string message, Exception inner) : base(message, inner) { }
}
