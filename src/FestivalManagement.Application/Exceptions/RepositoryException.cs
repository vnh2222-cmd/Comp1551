namespace FestivalManagement.Application.Exceptions;

/// <summary>
/// Wraps infrastructure failures so the application layer can return a safe message.
/// </summary>
public sealed class RepositoryException : Exception
{
    public RepositoryException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
