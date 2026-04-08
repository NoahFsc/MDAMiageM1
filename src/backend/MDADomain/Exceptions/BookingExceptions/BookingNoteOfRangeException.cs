namespace MDADomain.Exceptions.BookingExceptions;

[Serializable]
public class BookingNoteOutOfRangeException : Exception
{
    public BookingNoteOutOfRangeException() : base("La note doit être comprise entre 1 et 5.") { }
    public BookingNoteOutOfRangeException(string message) : base(message) { }
    public BookingNoteOutOfRangeException(string message, Exception inner) : base(message, inner) { }
}
