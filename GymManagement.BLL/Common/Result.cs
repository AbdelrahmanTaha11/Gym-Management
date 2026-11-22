
namespace GymManagement.BLL.Common;

public sealed record Result(bool Success , string? error = null , ResultKind kind = ResultKind.Ok)
{
    public static Result Ok() => new Result(true);

    public static Result Fail(string error , ResultKind kind = ResultKind.Conflict ) 
        => new Result(false , error , kind);

    public static Result NotFound(string error = "Not Found")
        => new Result(false, error , ResultKind.NotFound);

    public static Result Validation(string error)
        => new Result(false, error, ResultKind.ValidationFailed);

}
public sealed record Result<T>(bool Success, T? Value , string? error = null , ResultKind kind = ResultKind.Ok)
{
    public static Result<T> Ok( T value ) => new(true , value);

    public static Result<T> Fail(string error , ResultKind kind = ResultKind.Conflict ) 
        => new (false,default , error , kind);

    public static Result<T> NotFound(string error = "Not Found")
        => new (false, default ,error , ResultKind.NotFound);

    public static Result<T> Validation(string error)
        => new(false, default ,error, ResultKind.ValidationFailed);

}
