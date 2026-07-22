using StudentManagement.Application.DTOs;
using StudentManagement.Domain.Common;

namespace StudentManagement.Application.Interfaces;

/// <summary>
/// Defines business operations for managing students.
/// </summary>
public interface IStudentService
{
    /// <summary>Returns all students.</summary>
    Task<PagedList<StudentResponseDto>> GetAllStudentsAsync(PaginationParameter pagination);

    /// <summary>Returns a student by its identifier.</summary>
    Task<StudentResponseDto> GetStudentByIdAsync(int id);

    /// <summary>Creates a new student, or updates an existing one when <see cref="StudentRequestDto.Id"/> is set, and returns the saved record.</summary>
    Task AddUpdateStudentAsync(StudentRequestDto request);

    /// <summary>Soft Deletes a student by its identifier.</summary>
    Task DeleteStudentAsync(int id);
}
