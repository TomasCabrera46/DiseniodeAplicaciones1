namespace Domain.ExceptionsDomain;

public class TaskException : Exception
{
    public TaskException(string message) : base(message)
    {
    }
}