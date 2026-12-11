namespace PagePal.Services.Common;

/// <summary>
/// Outcome of a business operation. Services report expected failures through this type
/// instead of throwing, so the web layer can show a friendly message.
/// </summary>
public class ServiceResult
{
    protected ServiceResult(bool succeeded, string? error)
    {
        Succeeded = succeeded;
        Error = error;
    }

    public bool Succeeded { get; }

    public string? Error { get; }

    public static ServiceResult Ok() => new(true, null);

    public static ServiceResult Fail(string error) => new(false, error);
}

/// <summary>
/// Outcome of a business operation that produces a value on success.
/// </summary>
public sealed class ServiceResult<T> : ServiceResult
{
    private ServiceResult(bool succeeded, string? error, T? value)
        : base(succeeded, error)
    {
        Value = value;
    }

    public T? Value { get; }

    public static ServiceResult<T> Ok(T value) => new(true, null, value);

    public static new ServiceResult<T> Fail(string error) => new(false, error, default);
}
