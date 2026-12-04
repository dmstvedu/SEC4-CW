namespace SimpleSchedule.Web.Services;

public class ServiceResult
{
    public bool IsSuccess { get; protected init; }
    public string? ErrorMessage { get; protected init; }

    public static ServiceResult Success() => new() { IsSuccess = true };

    public static ServiceResult Failure(string errorMessage) =>
        new() { IsSuccess = false, ErrorMessage = errorMessage };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; private init; }

    public static ServiceResult<T> Success(T data) =>
        new() { IsSuccess = true, Data = data };

    public new static ServiceResult<T> Failure(string errorMessage) =>
        new() { IsSuccess = false, ErrorMessage = errorMessage };
}
