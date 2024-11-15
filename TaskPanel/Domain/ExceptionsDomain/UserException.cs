namespace Domain.ExceptionsDomain;

public class UserException : Exception
{
    public UserException(string message) : base(message)
    {
    }
}