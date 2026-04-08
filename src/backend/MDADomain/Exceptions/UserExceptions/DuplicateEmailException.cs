namespace MDADomain.Exceptions.UserExceptions;

[Serializable]
public class DuplicateEmailException : Exception
{
    public DuplicateEmailException() : base("Cette adresse email est déjà utilisée.") { }
    public DuplicateEmailException(string message) : base(message) { }
    public DuplicateEmailException(string message, Exception inner) : base(message, inner) { }
}
