namespace MDADomain.Exceptions.ListingExceptions;

[Serializable]
public class InvalidListingOwnerException : Exception
{
    public InvalidListingOwnerException() : base("Le propriétaire de l'annonce est invalide") { }
    public InvalidListingOwnerException(string message) : base(message) { }
    public InvalidListingOwnerException(string message, Exception inner) : base(message, inner) { }
}

