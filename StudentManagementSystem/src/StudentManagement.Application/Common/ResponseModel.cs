namespace StudentManagement.Application.Common;

public class ResponseModel
{
    public int StatusCode { get; set; }

    public object? Response { get; set; }

    public string? Error { get; set; }
}
