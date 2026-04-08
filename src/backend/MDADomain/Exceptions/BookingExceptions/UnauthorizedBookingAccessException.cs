namespace MDADomain.Exceptions.BookingExceptions;

[Serializable]
public class UnauthorizedBookingAccessException : Exception
{
    public UnauthorizedBookingAccessException() : base("Accès non autorisé à cette réservation.") { }
    public UnauthorizedBookingAccessException(string message) : base(message) { }
    public UnauthorizedBookingAccessException(string message, Exception inner) : base(message, inner) { }
}
