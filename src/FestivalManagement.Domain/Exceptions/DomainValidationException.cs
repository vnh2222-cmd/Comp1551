namespace FestivalManagement.Domain.Exceptions;

/// <summary>
/// Represents a violation of a rule that must always be true for a domain object.
/// </summary>
public sealed class DomainValidationException : Exception
{
    public DomainValidationException(string message)
        : base(message)
    {
    }
}
