namespace StudentManagement.Application.Exceptions;

public class BadRequestException(string message) : Exception(message)
{
}
