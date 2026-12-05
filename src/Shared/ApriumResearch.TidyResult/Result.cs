namespace ApriumResearch.TidyResult;

/// <summary>
/// Base result class representing the result of an operation.
/// </summary>
/// <typeparam name="T"></typeparam>
public sealed class Result<T>
{
    private readonly T? _value;
    private readonly Error? _error;

    /// <summary>
    /// Success constructor.
    /// </summary>
    /// <param name="value"></param>
    private Result(T value)
    {
        IsSuccess = true;
        _value = value;
        _error = null;
    }

    /// <summary>
    /// Failure constructor.
    /// </summary>
    /// <param name="error"></param>
    private Result(Error error)
    {
        IsSuccess = false;
        _value = default;
        _error = error;
    }

    public T? GetValue()
    {
        return _value;
    }

    public Error? GetError()
    {
        return _error;
    }

    public bool IsSuccess { get; }

    public static Result<T> Success(T value)
    {
        return new Result<T>(value);
    }

    public static Result<T> Failure(Error error)
    {
        return new Result<T>(error);
    }

    /// <summary>
    /// Implicitly convert a source type T to target type Result{T},
    /// for methods with return type of {Result{T}}.
    /// </summary>
    /// <param name="value"></param>
    /// <returns>Success(value), an instance of the target type Result{T}.</returns>
    public static implicit operator Result<T>(T value)
    {
        return Success(value);
    }

    /// <summary>
    /// Implicitly convert a source type <see cref="Error"/> to target type Result{T}.
    /// </summary>
    /// <param name="error"></param>
    /// <returns>Failure(error), an instance of the target type Result{T}.</returns>
    public static implicit operator Result<T>(Error error)
    {
        return Failure(error);
    }
}