namespace BankCore.Core;

public class OperationResult<T>
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty; // <-- ADD THIS
    public T? Data { get; set; }
    public string? Error { get; set; }

    // 1 parameter version - for when we just return data
    public static OperationResult<T> Success(T data) =>
    new OperationResult<T> { IsSuccess = true, Data = data };

    // 2 parameter version - for when we return data + message <-- ADD THIS
    public static OperationResult<T> Success(T data, string message) =>
    new OperationResult<T> { IsSuccess = true, Data = data, Message = message };

    public static OperationResult<T> Failure(string error) =>
    new OperationResult<T> { IsSuccess = false, Error = error, Message = error };
}