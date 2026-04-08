namespace MDADomain.Exceptions.UnavailabilityExceptions;

[Serializable]
public class InvalidUnavailabilityDatesException : Exception
{
    public InvalidUnavailabilityDatesException() : base("La date de début doit être antérieure à la date de fin.") { }
    public InvalidUnavailabilityDatesException(string message) : base(message) { }
    public InvalidUnavailabilityDatesException(string message, Exception inner) : base(message, inner) { }
}
