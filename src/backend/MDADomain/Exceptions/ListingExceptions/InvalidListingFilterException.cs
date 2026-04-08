namespace MDADomain.Exceptions.ListingExceptions;

public class InvalidListingFilterException : Exception
{
    public InvalidListingFilterException() : base("Le filtre de recherche est invalide.") { }
    public InvalidListingFilterException(string message) : base(message) { }
    public InvalidListingFilterException(string message, Exception inner) : base(message, inner) { }
}
