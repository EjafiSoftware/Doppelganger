namespace Ejafi.Lookalike;

/// <summary>Reports that Lookalike can't build an object the way the test configured it.</summary>
public class LookalikeException : Exception
{
    /// <summary>Reports a failure that <paramref name="message"/> describes.</summary>
    public LookalikeException(string message)
        : base(message)
    {
    }

    /// <summary>Reports a failure that <paramref name="innerException"/> caused.</summary>
    public LookalikeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
