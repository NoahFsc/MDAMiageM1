namespace MDADomain.Exceptions.UnavailabilityExceptions;

[Serializable]
public class UnavailabilityNotFoundException : Exception
{
    public UnavailabilityNotFoundException() : base("Indisponibilité introuvable.") { }
    public UnavailabilityNotFoundException(string message) : base(message) { }
    public UnavailabilityNotFoundException(string message, Exception inner) : base(message, inner) { }
}
