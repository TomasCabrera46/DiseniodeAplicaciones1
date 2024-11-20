namespace Domain.ExceptionsDomain;

public class CommentException : Exception
{
    public CommentException(string message) : base(message)
    {
    }
}