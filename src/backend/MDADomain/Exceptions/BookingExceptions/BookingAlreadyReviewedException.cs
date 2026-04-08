namespace MDADomain.Exceptions.BookingExceptions;

[Serializable]
public class BookingAlreadyReviewedException : Exception
{
    public BookingAlreadyReviewedException() : base("Cette réservation a déjà reçu un avis.") { }
    public BookingAlreadyReviewedException(string message) : base(message) { }
    public BookingAlreadyReviewedException(string message, Exception inner) : base(message, inner) { }
}

