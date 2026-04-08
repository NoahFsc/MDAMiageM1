namespace MDADomain.Exceptions.ListingExceptions;

[Serializable]
public class ListingNotFoundException : Exception
{
    public ListingNotFoundException() : base("Annonce introuvable.") { }
    public ListingNotFoundException(string message) : base(message) { }
    public ListingNotFoundException(string message, Exception inner) : base(message, inner) { }
}
