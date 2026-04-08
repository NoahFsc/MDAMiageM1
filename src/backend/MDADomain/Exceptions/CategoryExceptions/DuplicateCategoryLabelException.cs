namespace MDADomain.Exceptions.CategoryExceptions;

[Serializable]
public class DuplicateCategoryLabelException : Exception
{
    public DuplicateCategoryLabelException() : base("Une catégorie avec ce label existe déjà") { }
    public DuplicateCategoryLabelException(string message) : base(message) { }
    public DuplicateCategoryLabelException(string message, Exception inner) : base(message, inner) { }
}

