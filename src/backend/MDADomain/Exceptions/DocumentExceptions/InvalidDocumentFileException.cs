namespace MDADomain.Exceptions.DocumentExceptions;

[Serializable]
public class InvalidDocumentFileException : Exception
{
    public InvalidDocumentFileException() : base("Le fichier du document est invalide.") { }
    public InvalidDocumentFileException(string message) : base(message) { }
    public InvalidDocumentFileException(string message, Exception inner) : base(message, inner) { }
}
