namespace StudentManagement.Application.Exceptions;

public class NotFoundException : BadRequestException
{
    public NotFoundException(string entity, int id) : base($"{entity} with {id} not found!")
    {

    }

    public NotFoundException(string entity, string value) : base($"{entity} with {value} not found!")
    {

    }
}
