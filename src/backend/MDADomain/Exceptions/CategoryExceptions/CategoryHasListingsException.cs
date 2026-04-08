namespace MDADomain.Exceptions.CategoryExceptions;

[Serializable]
public class CategoryHasListingsException : Exception
{
    public CategoryHasListingsException() : base("Impossible de supprimer cette catégorie car des annonces y sont associées.") { }
    public CategoryHasListingsException(string message) : base(message) { }
    public CategoryHasListingsException(string message, Exception inner) : base(message, inner) { }
}
