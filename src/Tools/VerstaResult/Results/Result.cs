namespace VerstaResult.Results;

public sealed record Result<T>
{
    public bool IsSuccess { get; init; }
    public bool IsFailure => !IsSuccess;
    public T? Value { get; init; }
    public string? Error { get; init; }

    public static Result<T> Success(T value) =>
        new()
        {
            IsSuccess = true,
            Value = value
        };

    public static Result<T> CreateFailure() =>
        new()
        {
            IsSuccess = false,
        };
    
    public static Result<T> CreateFailure(string error) =>
        new()
        {
            IsSuccess = false,
            Error = error
        };
    
    public T WithValue() => Value ??  throw new InvalidOperationException();

    public string WithError() => Error ?? "Errors occured";
}