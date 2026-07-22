namespace StudentManagement.Application.Common;

public class LogContextModel
{
    public long UserId { get; set; }
    public string EventType { get; set; }
    public string IPAddress { get; set; }
    public string APIType { get; set; }
    public string APIRoute { get; set; }
    public int? StatusCode { get; set; }
    public string UserAgent { get; set; }
}
