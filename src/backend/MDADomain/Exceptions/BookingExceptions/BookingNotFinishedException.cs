namespace MDADomain.Exceptions.BookingExceptions;

[Serializable]
public class BookingNotFinishedException : Exception
{
    public BookingNotFinishedException() : base("La réservation n'est pas terminée.") { }
    public BookingNotFinishedException(string message) : base(message) { }
    public BookingNotFinishedException(string message, Exception inner) : base(message, inner) { }
}

