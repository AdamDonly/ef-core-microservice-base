namespace Shared.Kernel;

public sealed record Error(string Message, string? StackTrace, string ExceptionType)
{
    public static Error From(Exception ex) =>
        new(ex.Message, ex.StackTrace, ex.GetType().Name);

    public static Error FromMessage(string message) =>
        new(message, null, nameof(Error));
}
