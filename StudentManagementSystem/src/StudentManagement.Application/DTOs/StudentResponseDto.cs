using System.Linq.Expressions;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.DTOs;

public class StudentResponseDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int Age { get; set; }

    public string Course { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }

    public static Expression<Func<Student, StudentResponseDto>> ToDTO()
    {
        Expression<Func<Student, StudentResponseDto>> exp =
            x => new StudentResponseDto
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Age = x.Age,
                Course = x.Course,
                CreatedDate = x.CreatedDate
            };
        return exp;
    }
}
