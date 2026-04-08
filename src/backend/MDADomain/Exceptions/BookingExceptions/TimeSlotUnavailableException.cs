namespace MDADomain.Exceptions.BookingExceptions;

[Serializable]
public class TimeSlotUnavailableException : Exception
{
    public TimeSlotUnavailableException() : base("Le créneau demandé n'est pas disponible.") { }
    public TimeSlotUnavailableException(string message) : base(message) { }
    public TimeSlotUnavailableException(string message, Exception inner) : base(message, inner) { }
}
