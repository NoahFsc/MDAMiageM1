namespace MDADomain.Exceptions.ListingExceptions;

[Serializable]
public class InvalidListingDetailsException : Exception
{
    public InvalidListingDetailsException() : base("Les détails de l'annonce ne peuvent pas être vides") { }
    public InvalidListingDetailsException(string message) : base(message) { }
    public InvalidListingDetailsException(string message, Exception inner) : base(message, inner) { }
}

