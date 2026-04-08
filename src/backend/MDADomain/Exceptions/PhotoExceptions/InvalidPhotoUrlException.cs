namespace MDADomain.Exceptions.PhotoExceptions;

[Serializable]
public class InvalidPhotoUrlException : Exception
{
    public InvalidPhotoUrlException() : base("L'URL de la photo ne peut pas être vide") { }
    public InvalidPhotoUrlException(string message) : base(message) { }
    public InvalidPhotoUrlException(string message, Exception inner) : base(message, inner) { }
}

