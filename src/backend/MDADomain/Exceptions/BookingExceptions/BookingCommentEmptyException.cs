namespace MDADomain.Exceptions.BookingExceptions;

[Serializable]
public class BookingCommentEmptyException : Exception
{
    public BookingCommentEmptyException() : base("Le commentaire ne doit pas être vide.") { }
    public BookingCommentEmptyException(string message) : base(message) { }
    public BookingCommentEmptyException(string message, Exception inner) : base(message, inner) { }
}
