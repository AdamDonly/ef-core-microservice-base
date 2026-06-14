namespace Shared.Kernel;

public class Result
{
    public bool IsSuccess { get; }
    public Error? Error { get; }

    protected Result(bool isSuccess, Error? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Ok() => new(true, null);
    public static Result Fail(Exception ex) => new(false, Error.From(ex));
    public static Result Fail(string message) => new(false, Error.FromMessage(message));
}


public sealed class Result<T> : Result
{
    public T? Payload { get; }

    private Result(bool isSuccess, T? payload, Error? error) : base(isSuccess, error)
    {
        Payload = payload;
    }

    public static Result<T> Ok(T payload) => new(true, payload, null);
    public new static Result<T> Fail(Exception ex) => new(false, default, Error.From(ex));
    public new static Result<T> Fail(string message) => new(false, default, Error.FromMessage(message));

    public new static Result<T> Fail(Error error) => new(false, default, error);
}