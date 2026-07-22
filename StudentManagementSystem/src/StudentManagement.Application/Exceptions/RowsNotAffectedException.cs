namespace StudentManagement.Application.Exceptions;

public class RowsNotAffectedException(string action) : BadRequestException($"No record {action}!")
{
}
