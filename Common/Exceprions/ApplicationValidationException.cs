namespace Common.Exceprions;

public class ApplicationValidationException : Exception
{
    public ApplicationValidationException()
    {
    }

    public ApplicationValidationException(string message) : base(message)
    {
    }
}
