namespace MDADomain.Exceptions.BookingExceptions;

[Serializable]
public class InvalidBookingStatusTransitionException : Exception
{
    public InvalidBookingStatusTransitionException() : base("Transition de statut de réservation invalide.") { }
    public InvalidBookingStatusTransitionException(string message) : base(message) { }
    public InvalidBookingStatusTransitionException(string message, Exception inner) : base(message, inner) { }
}
