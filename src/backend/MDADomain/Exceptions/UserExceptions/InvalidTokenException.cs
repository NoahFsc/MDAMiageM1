namespace MDADomain.Exceptions.UserExceptions;

[Serializable]
public class InvalidTokenException : Exception
{
    public InvalidTokenException() : base("Token expiré ou invalide.") { }
    public InvalidTokenException(string message) : base(message) { }
    public InvalidTokenException(string message, Exception inner) : base(message, inner) { }
}
