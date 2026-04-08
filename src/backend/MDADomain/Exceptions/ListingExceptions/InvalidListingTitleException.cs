namespace MDADomain.Exceptions.ListingExceptions;

[Serializable]
public class InvalidListingTitleException : Exception
{
    public InvalidListingTitleException() : base("Le titre de l'annonce ne peut pas être vide") { }
    public InvalidListingTitleException(string message) : base(message) { }
    public InvalidListingTitleException(string message, Exception inner) : base(message, inner) { }
}

