namespace MDADomain.Exceptions.UserExceptions;

[Serializable]
public class UserBlockedException : Exception
{
    public UserBlockedException() : base("Ce compte utilisateur est bloqué.") { }
    public UserBlockedException(string message) : base(message) { }
    public UserBlockedException(string message, Exception inner) : base(message, inner) { }
}
