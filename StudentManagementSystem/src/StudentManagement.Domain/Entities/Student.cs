using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Entities;

/// <summary>
/// Represents a student in the system.
/// </summary>
public class Student : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int Age { get; set; }

    public string Course { get; set; } = string.Empty;

}
