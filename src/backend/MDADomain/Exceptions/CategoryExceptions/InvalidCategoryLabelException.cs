namespace MDADomain.Exceptions.CategoryExceptions;

[Serializable]
public class InvalidCategoryLabelException : Exception
{
    public InvalidCategoryLabelException() : base("Le label de la catégorie ne peut pas être vide") { }
    public InvalidCategoryLabelException(string message) : base(message) { }
    public InvalidCategoryLabelException(string message, Exception inner) : base(message, inner) { }
}

