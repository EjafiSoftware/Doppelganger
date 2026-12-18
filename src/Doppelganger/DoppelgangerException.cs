namespace Doppelganger;

/// <summary>Thrown when Doppelganger cannot build an object as configured.</summary>
public sealed class DoppelgangerException : Exception
{
    /// <summary>Creates the exception.</summary>
    public DoppelgangerException(string message)
        : base(message)
    {
    }

    /// <summary>Creates the exception with an inner cause.</summary>
    public DoppelgangerException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
