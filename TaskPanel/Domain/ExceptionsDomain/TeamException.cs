namespace Domain.ExceptionsDomain;

public class TeamException : Exception
{
    public TeamException(string message) : base(message)
    {
    }
}