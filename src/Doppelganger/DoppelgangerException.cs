namespace Doppelganger;

/// <summary>Reports that Doppelganger can't build an object the way the test configured it.</summary>
public class DoppelgangerException : Exception
{
    /// <summary>Reports a failure that <paramref name="message"/> describes.</summary>
    public DoppelgangerException(string message)
        : base(message)
    {
    }

    /// <summary>Reports a failure that <paramref name="innerException"/> caused.</summary>
    public DoppelgangerException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
