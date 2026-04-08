namespace MDADomain.Exceptions.ConversationExceptions;

[Serializable]
public class DuplicateConversationException : Exception
{
    public DuplicateConversationException() : base("Une conversation existe déjà entre ces utilisateurs pour cette annonce.") { }
    public DuplicateConversationException(string message) : base(message) { }
    public DuplicateConversationException(string message, Exception inner) : base(message, inner) { }
}
