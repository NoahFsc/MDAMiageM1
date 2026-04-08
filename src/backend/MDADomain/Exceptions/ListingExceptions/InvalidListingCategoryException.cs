namespace MDADomain.Exceptions.ListingExceptions;

[Serializable]
public class InvalidListingCategoryException : Exception
{
    public InvalidListingCategoryException() : base("La catégorie de l'annonce est invalide") { }
    public InvalidListingCategoryException(string message) : base(message) { }
    public InvalidListingCategoryException(string message, Exception inner) : base(message, inner) { }
}

