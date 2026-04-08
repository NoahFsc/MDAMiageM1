namespace MDADomain.Exceptions.BookingExceptions;

[Serializable]
public class MissingBookingPhotosException : Exception
{
    public MissingBookingPhotosException() : base("Des photos sont requises pour cette transition de statut.") { }
    public MissingBookingPhotosException(string message) : base(message) { }
    public MissingBookingPhotosException(string message, Exception inner) : base(message, inner) { }
}
