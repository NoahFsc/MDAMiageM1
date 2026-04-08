namespace MDADomain.Exceptions.BookingExceptions;

[Serializable]
public class SelfBookingException : Exception
{
    public SelfBookingException() : base("Un propriétaire ne peut pas réserver sa propre annonce.") { }
    public SelfBookingException(string message) : base(message) { }
    public SelfBookingException(string message, Exception inner) : base(message, inner) { }
}
