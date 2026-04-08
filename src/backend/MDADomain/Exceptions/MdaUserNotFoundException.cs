namespace MDADomain.Exceptions;

[Serializable]
public class MdaUserNotFoundException : Exception
{
    public MdaUserNotFoundException() : base() { }
    public MdaUserNotFoundException(string message) : base(message) { }
    public MdaUserNotFoundException(string message, Exception inner) : base(message, inner) { }
}
