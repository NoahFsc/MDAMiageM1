namespace MDADomain.Exceptions.UserExceptions;

[Serializable]
public class UserNotFoundException : Exception
{
    public UserNotFoundException() : base("Utilisateur introuvable.") { }
    public UserNotFoundException(string message) : base(message) { }
    public UserNotFoundException(string message, Exception inner) : base(message, inner) { }
}
