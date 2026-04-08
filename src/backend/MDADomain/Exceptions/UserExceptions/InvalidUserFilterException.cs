namespace MDADomain.Exceptions.UserExceptions;

[Serializable]
public class InvalidUserFilterException : Exception
{
    public InvalidUserFilterException() : base("Le filtre de recherche est invalide.") { }
    public InvalidUserFilterException(string message) : base(message) { }
    public InvalidUserFilterException(string message, Exception inner) : base(message, inner) { }
}
