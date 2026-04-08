namespace MDADomain.Exceptions.PhotoExceptions;

[Serializable]
public class InvalidPhotoIndexException : Exception
{
    public InvalidPhotoIndexException() : base("L'index de la photo doit être positif ou nul") { }
    public InvalidPhotoIndexException(string message) : base(message) { }
    public InvalidPhotoIndexException(string message, Exception inner) : base(message, inner) { }
}

