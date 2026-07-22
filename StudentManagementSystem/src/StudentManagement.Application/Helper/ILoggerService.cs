using StudentManagement.Domain.Enums;

namespace StudentManagement.Application.Helper;

public interface ILoggerService
{
    void Error(string message, EventTypeEnum eventType);
}
