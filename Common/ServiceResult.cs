namespace WebAppHospital.Common;

public class ServiceResult
{
    public bool Success { get; private init; }
    public string? ErrorMessage { get; private init; }
    public int StatusCode { get; private init; }

    public static ServiceResult Ok(int statusCode = 200)
        => new() { Success = true, StatusCode = statusCode };

    public static ServiceResult Fail(string error, int statusCode)
        => new() { Success = false, ErrorMessage = error, StatusCode = statusCode };
}