using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Moq;
using StudentManagement.Application.DTOs;
using StudentManagement.Application.Exceptions;
using StudentManagement.Application.Services;
using StudentManagement.Domain.Common;
using StudentManagement.Domain.Entities;
using StudentManagement.Domain.Interfaces;
using Xunit;
using ValidationException = StudentManagement.Application.Exceptions.ValidationException;

namespace StudentManagement.Test.Services;

public class TestStudentDbContext(DbContextOptions<TestStudentDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students { get; set; } = null!;
}

public class StudentServiceTests
{
    private static TestStudentDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<TestStudentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new TestStudentDbContext(options);
    }

    private static Mock<IRepository<Student>> CreateRepositoryMock(TestStudentDbContext context)
    {
        var repository = new Mock<IRepository<Student>>();

        repository.Setup(x => x.AsQueryable()).Returns(context.Students);
        repository.Setup(x => x.AddAsync(It.IsAny<Student>()))
            .Returns((Student student) => context.Students.AddAsync(student).AsTask());
        repository.Setup(x => x.Update(It.IsAny<Student>()))
            .Callback((Student student) => context.Students.Update(student));
        repository.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(() => context.SaveChangesAsync());

        return repository;
    }

    private static Mock<IValidator<StudentRequestDto>> CreateValidValidatorMock()
    {
        var validator = new Mock<IValidator<StudentRequestDto>>();

        validator.Setup(x => x.ValidateAsync(It.IsAny<StudentRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        return validator;
    }

    private static Student CreateStudent(int id, string name, string email, string course, bool isActive = true)
    {
        return new Student
        {
            Id = id,
            Name = name,
            Email = email,
            Age = 20,
            Course = course,
            IsActive = isActive,
            CreatedDate = DateTime.UtcNow
        };
    }

    // ---------- GetAllStudentsAsync ----------

    [Fact]
    public async Task GetAllStudentsAsync_ReturnsOnlyActiveStudents()
    {
        // Arrange
        using var context = CreateContext();
        context.Students.AddRange(
            CreateStudent(1, "Alice", "alice@test.com", "Math"),
            CreateStudent(2, "Bob", "bob@test.com", "Science", isActive: false));
        await context.SaveChangesAsync();

        var service = new StudentService(CreateRepositoryMock(context).Object, CreateValidValidatorMock().Object);

        // Act
        var result = await service.GetAllStudentsAsync(new PaginationParameter());

        // Assert
        var item = Assert.Single(result.Items!);
        Assert.Equal("Alice", item.Name);
    }

    [Fact]
    public async Task GetAllStudentsAsync_FiltersBySearchTerm()
    {
        // Arrange
        using var context = CreateContext();
        context.Students.AddRange(
            CreateStudent(1, "Alice", "alice@test.com", "Math"),
            CreateStudent(2, "Bob", "bob@test.com", "Science"));
        await context.SaveChangesAsync();

        var service = new StudentService(CreateRepositoryMock(context).Object, CreateValidValidatorMock().Object);

        // Act
        var result = await service.GetAllStudentsAsync(new PaginationParameter { SearchTerm = "Science" });

        // Assert
        var item = Assert.Single(result.Items!);
        Assert.Equal("Bob", item.Name);
    }

    [Fact]
    public async Task GetAllStudentsAsync_NoActiveStudents_ReturnsEmpty()
    {
        // Arrange
        using var context = CreateContext();
        context.Students.Add(CreateStudent(1, "Alice", "alice@test.com", "Math", isActive: false));
        await context.SaveChangesAsync();

        var service = new StudentService(CreateRepositoryMock(context).Object, CreateValidValidatorMock().Object);

        // Act
        var result = await service.GetAllStudentsAsync(new PaginationParameter());

        // Assert
        Assert.Empty(result.Items!);
        Assert.Equal(0, result.TotalCount);
    }

    // ---------- GetStudentByIdAsync ----------

    [Fact]
    public async Task GetStudentByIdAsync_ExistingActiveStudent_ReturnsStudent()
    {
        // Arrange
        using var context = CreateContext();
        context.Students.Add(CreateStudent(1, "Alice", "alice@test.com", "Math"));
        await context.SaveChangesAsync();

        var service = new StudentService(CreateRepositoryMock(context).Object, CreateValidValidatorMock().Object);

        // Act
        var result = await service.GetStudentByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Alice", result.Name);
    }

    [Fact]
    public async Task GetStudentByIdAsync_StudentNotFound_ThrowsNotFoundException()
    {
        // Arrange
        using var context = CreateContext();
        var service = new StudentService(CreateRepositoryMock(context).Object, CreateValidValidatorMock().Object);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => service.GetStudentByIdAsync(99));
    }

    [Fact]
    public async Task GetStudentByIdAsync_InactiveStudent_ThrowsNotFoundException()
    {
        // Arrange
        using var context = CreateContext();
        context.Students.Add(CreateStudent(1, "Alice", "alice@test.com", "Math", isActive: false));
        await context.SaveChangesAsync();

        var service = new StudentService(CreateRepositoryMock(context).Object, CreateValidValidatorMock().Object);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => service.GetStudentByIdAsync(1));
    }

    // ---------- AddUpdateStudentAsync ----------

    [Fact]
    public async Task AddUpdateStudentAsync_NewStudent_AddsStudent()
    {
        // Arrange
        using var context = CreateContext();
        var service = new StudentService(CreateRepositoryMock(context).Object, CreateValidValidatorMock().Object);
        var request = new StudentRequestDto { Id = 0, Name = "Alice", Email = "alice@test.com", Age = 20, Course = "Math" };

        // Act
        await service.AddUpdateStudentAsync(request);

        // Assert
        var saved = Assert.Single(context.Students);
        Assert.Equal("Alice", saved.Name);
    }

    [Fact]
    public async Task AddUpdateStudentAsync_ExistingStudent_UpdatesStudent()
    {
        // Arrange
        using var context = CreateContext();
        context.Students.Add(CreateStudent(1, "Alice", "alice@test.com", "Math"));
        await context.SaveChangesAsync();

        var service = new StudentService(CreateRepositoryMock(context).Object, CreateValidValidatorMock().Object);
        var request = new StudentRequestDto { Id = 1, Name = "Alice Updated", Email = "alice@test.com", Age = 21, Course = "Physics" };

        // Act
        await service.AddUpdateStudentAsync(request);

        // Assert
        var saved = await context.Students.FirstAsync(x => x.Id == 1);
        Assert.Equal("Alice Updated", saved.Name);
        Assert.Equal("Physics", saved.Course);
    }

    [Fact]
    public async Task AddUpdateStudentAsync_ValidationFails_ThrowsValidationException()
    {
        // Arrange
        using var context = CreateContext();
        var validator = new Mock<IValidator<StudentRequestDto>>();
        validator.Setup(x => x.ValidateAsync(It.IsAny<StudentRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] { new ValidationFailure("Name", "Name is required.") }));

        var service = new StudentService(CreateRepositoryMock(context).Object, validator.Object);
        var request = new StudentRequestDto { Id = 0, Name = "", Email = "alice@test.com", Age = 20, Course = "Math" };

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() => service.AddUpdateStudentAsync(request));
    }

    [Fact]
    public async Task AddUpdateStudentAsync_DuplicateEmail_ThrowsBadRequestException()
    {
        // Arrange
        using var context = CreateContext();
        context.Students.Add(CreateStudent(1, "Alice", "alice@test.com", "Math"));
        await context.SaveChangesAsync();

        var service = new StudentService(CreateRepositoryMock(context).Object, CreateValidValidatorMock().Object);
        var request = new StudentRequestDto { Id = 0, Name = "Bob", Email = "alice@test.com", Age = 22, Course = "Science" };

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => service.AddUpdateStudentAsync(request));
    }

    [Fact]
    public async Task AddUpdateStudentAsync_UpdateNonExistentStudent_ThrowsNotFoundException()
    {
        // Arrange
        using var context = CreateContext();
        var service = new StudentService(CreateRepositoryMock(context).Object, CreateValidValidatorMock().Object);
        var request = new StudentRequestDto { Id = 99, Name = "Alice", Email = "alice@test.com", Age = 20, Course = "Math" };

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => service.AddUpdateStudentAsync(request));
    }

    // ---------- DeleteStudentAsync ----------

    [Fact]
    public async Task DeleteStudentAsync_ExistingStudent_SoftDeletesStudent()
    {
        // Arrange
        using var context = CreateContext();
        context.Students.Add(CreateStudent(1, "Alice", "alice@test.com", "Math"));
        await context.SaveChangesAsync();

        var service = new StudentService(CreateRepositoryMock(context).Object, CreateValidValidatorMock().Object);

        // Act
        await service.DeleteStudentAsync(1);

        // Assert
        var student = await context.Students.FirstAsync(x => x.Id == 1);
        Assert.False(student.IsActive);
    }

    [Fact]
    public async Task DeleteStudentAsync_StudentNotFound_ThrowsNotFoundException()
    {
        // Arrange
        using var context = CreateContext();
        var service = new StudentService(CreateRepositoryMock(context).Object, CreateValidValidatorMock().Object);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => service.DeleteStudentAsync(99));
    }
}
