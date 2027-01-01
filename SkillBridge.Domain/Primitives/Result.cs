namespace SkillBridge.Domain.Primitives;

/// <summary>What a service returns: a value when it succeeds, or an error.</summary>
public class Result<T>
{
    public T? Value { get; }
    public Error? Error { get; }
    public bool IsSuccess => Error is null;

    private Result(T value) => Value = value;
    private Result(Error error) => Error = error;

    // A service writes "return value;" or "return Error.NotFound(...);" and it becomes a Result.
    public static implicit operator Result<T>(T value) => new(value);
    public static implicit operator Result<T>(Error error) => new(error);
}
