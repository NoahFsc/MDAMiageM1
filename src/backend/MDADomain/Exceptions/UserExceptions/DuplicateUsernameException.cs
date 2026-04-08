namespace MDADomain.Exceptions.UserExceptions;

[Serializable]
public class DuplicateUsernameException : Exception
{
    public DuplicateUsernameException() : base("Ce nom d'utilisateur est déjà utilisé.") { }
    public DuplicateUsernameException(string message) : base(message) { }
    public DuplicateUsernameException(string message, Exception inner) : base(message, inner) { }
}
