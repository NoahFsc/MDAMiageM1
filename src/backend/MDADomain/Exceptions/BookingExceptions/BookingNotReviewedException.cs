namespace MDADomain.Exceptions.BookingExceptions;

[Serializable]
public class BookingNotReviewedException : Exception
{
    public BookingNotReviewedException() : base("Cette réservation n'a pas d'avis à supprimer.") { }
    public BookingNotReviewedException(string message) : base(message) { }
    public BookingNotReviewedException(string message, Exception inner) : base(message, inner) { }
}
