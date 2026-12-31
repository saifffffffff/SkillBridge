namespace SkillBridge.Domain.Primitives;

public class Result<T>
{
    public Error? Error { get; }
    public T? Value { get; }
    public bool IsSuccess { get; }
    public bool IsFailure { get; }

    public Result(T value)
    {
        Value = value;
        Error = null;
        IsSuccess = true;
        IsFailure = false;
    }

    public Result(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        Value = default;
        Error = error;
        IsSuccess = false;
        IsFailure = true;
    }

    public static implicit operator Result<T>(T value) => new(value);

    public static implicit operator Result<T>(Error error) => new(error);
}
