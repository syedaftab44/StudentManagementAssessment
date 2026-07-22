using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.DTOs;
using StudentManagement.Application.Exceptions;
using StudentManagement.Application.Extensions;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Common;
using StudentManagement.Domain.Entities;
using StudentManagement.Domain.Interfaces;
using System.Linq.Dynamic.Core;
using ValidationException = StudentManagement.Application.Exceptions.ValidationException;

namespace StudentManagement.Application.Services;

public class StudentService(
    IRepository<Student> studentRepository,
    IValidator<StudentRequestDto> validator) : IStudentService
{
    public async Task<PagedList<StudentResponseDto>> GetAllStudentsAsync(PaginationParameter pagination)
    {
        var query = studentRepository
            .AsQueryable()
            .Where(x => x.IsActive);

        // Search
        if (!string.IsNullOrWhiteSpace(pagination.SearchTerm))
        {
            var search = pagination.SearchTerm.Trim();

            query = query.Where(x =>
                x.Name.Contains(search) ||
                x.Email.Contains(search) ||
                x.Course.Contains(search));
        }

        // Sorting
        query = query.OrderBy($"{pagination.OrderBy} {pagination.SortOrder}");

        // Projection
        var result = query.Select(StudentResponseDto.ToDTO());

        return await result.ToPagedListAsync(pagination);
    }

    public async Task<StudentResponseDto> GetStudentByIdAsync(int id)
    {
        return await studentRepository
            .AsQueryable()
            .Where(x => x.Id == id && x.IsActive)
            .Select(StudentResponseDto.ToDTO())
            .FirstOrDefaultAsync()
            ?? throw new NotFoundException(nameof(Student), id);
    }

    public async Task AddUpdateStudentAsync(StudentRequestDto request)
    {
        await ValidateAsync(request);

        // Check for duplicate username
        bool studentExists = await studentRepository
            .AsQueryable()
            .AnyAsync(x =>
                x.Email == request.Email &&
                x.IsActive &&
                x.Id != request.Id);

        if (studentExists)
        {
            throw new BadRequestException("Email already exists.");
        }

        Student student = new();

        if (request.Id > 0)
        {
            student = await studentRepository
                .AsQueryable()
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.IsActive)
                ?? throw new NotFoundException(nameof(Student), request.Id);
        }
      
        student.Name = request.Name;
        student.Email = request.Email;
        student.Age = request.Age;
        student.Course = request.Course;

        if(request.Id > 0)
        {
            studentRepository.Update(student);
        }
        else
        {
           await studentRepository.AddAsync(student);
        }

        var rowsAffected = await studentRepository.SaveChangesAsync();

        if (rowsAffected == 0)
            throw new RowsNotAffectedException(request.Id == 0 ? "Inseted" : "Updated");
    }

    public async Task DeleteStudentAsync(int id)
    {
        var student = await studentRepository
            .AsQueryable()
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive)
            ?? throw new NotFoundException(nameof(Student), id);

        student.IsActive = false;
        studentRepository.Update(student);

        var rowsAffected = await studentRepository.SaveChangesAsync();

        if (rowsAffected == 0)
            throw new RowsNotAffectedException("Updated");
    }

    private async Task ValidateAsync(StudentRequestDto request)
    {
        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            throw new ValidationException(result.Errors.Select(x => x.ErrorMessage).ToArray());
        }
    }
}
