namespace MDADomain.Exceptions.UnavailabilityExceptions;

[Serializable]
public class UnauthorizedUnavailabilityAccessException : Exception
{
    public UnauthorizedUnavailabilityAccessException() : base("Vous n'êtes pas autorisé à gérer les indisponibilités de cette annonce.") { }
    public UnauthorizedUnavailabilityAccessException(string message) : base(message) { }
    public UnauthorizedUnavailabilityAccessException(string message, Exception inner) : base(message, inner) { }
}
