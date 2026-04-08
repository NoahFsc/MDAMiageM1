namespace MDADomain.Exceptions.CategoryExceptions;

[Serializable]
public class CategoryNotFoundException : Exception
{
    public CategoryNotFoundException() : base() { }
    public CategoryNotFoundException(string message) : base(message) { }
    public CategoryNotFoundException(string message, Exception inner) : base(message, inner) { }
}

