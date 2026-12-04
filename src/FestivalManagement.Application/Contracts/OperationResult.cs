namespace FestivalManagement.Application.Contracts;

/// <summary>
/// Represents the outcome of an application operation that does not return a value.
/// </summary>
public class OperationResult
{
    protected OperationResult(bool isSuccess, string? errorMessage)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
    }

    /// <summary>Indicates whether the requested use case completed successfully.</summary>
    public bool IsSuccess { get; }

    /// <summary>Contains a safe user-facing explanation when the operation fails.</summary>
    public string? ErrorMessage { get; }

    /// <summary>Creates a successful result for a command with no return value.</summary>
    public static OperationResult Success() => new(true, null);

    /// <summary>Creates a failed result without exposing an exception to the UI.</summary>
    public static OperationResult Failure(string message) => new(false, message);
}

/// <summary>
/// Represents the outcome of an application operation that returns a value.
/// </summary>
public sealed class OperationResult<T> : OperationResult
{
    private OperationResult(bool isSuccess, T? value, string? errorMessage)
        : base(isSuccess, errorMessage)
    {
        Value = value;
    }

    /// <summary>Contains the returned DTO when the operation succeeds.</summary>
    public T? Value { get; }

    /// <summary>Creates a successful result containing the requested value.</summary>
    public static OperationResult<T> Success(T value) => new(true, value, null);

    /// <summary>Creates a failed generic result with no value.</summary>
    public new static OperationResult<T> Failure(string message) => new(false, default, message);
}
