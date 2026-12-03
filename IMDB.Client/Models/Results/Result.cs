namespace IMDB.Client.Models.Results;

public class Result<T>
{
    public T? Data { get; }
    public bool IsSuccess { get; } = false;
    public string? Messsage { get; } = null;

    private Result(bool isSuccess, T? data, string? message = null)
    {
        IsSuccess = isSuccess;
        Data = data;
        Messsage = message;
    }

    public static Result<T> Success(T? data)
    {
        return new Result<T>(true, data);
    }
    public static Result<T> Failure(string message)
    {
        return new Result<T>(false, default, message);
    }
}
