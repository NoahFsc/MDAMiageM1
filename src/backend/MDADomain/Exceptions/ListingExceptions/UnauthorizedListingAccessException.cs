namespace MDADomain.Exceptions.ListingExceptions;

[Serializable]
public class UnauthorizedListingAccessException : Exception
{
    public UnauthorizedListingAccessException() : base("Vous n'êtes pas autorisé à modifier ou supprimer cette annonce.") { }
    public UnauthorizedListingAccessException(string message) : base(message) { }
    public UnauthorizedListingAccessException(string message, Exception inner) : base(message, inner) { }
}

