namespace StudentManagement.Application.Exceptions;

public class ValidationException(params string[] errors) : BadRequestException(string.Join(" | ", errors))
{
}

