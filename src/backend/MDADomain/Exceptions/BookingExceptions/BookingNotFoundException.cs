namespace MDADomain.Exceptions.BookingExceptions;

[Serializable]
public class BookingNotFoundException : Exception
{
    public BookingNotFoundException() : base("Réservation introuvable.") { }
    public BookingNotFoundException(string message) : base(message) { }
    public BookingNotFoundException(string message, Exception inner) : base(message, inner) { }
}
