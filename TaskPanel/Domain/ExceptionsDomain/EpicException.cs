namespace Domain.ExceptionsDomain;

public class EpicException : Exception
{
    public EpicException(String message) : base(message){}
}