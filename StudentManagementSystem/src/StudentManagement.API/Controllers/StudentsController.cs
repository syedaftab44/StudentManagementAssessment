using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.DTOs;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Common;

namespace StudentManagement.API.Controllers;

/// <summary>
/// Provides CRUD endpoints for managing students.
/// All endpoints require a valid JWT Bearer token.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentsController(IStudentService studentService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameter paginationParameter)
    {
        return Ok(await studentService.GetAllStudentsAsync(paginationParameter));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await studentService.GetStudentByIdAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> Save([FromBody] StudentRequestDto request)
    {
        await studentService.AddUpdateStudentAsync(request);
        return Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await studentService.DeleteStudentAsync(id);
        return Ok();
    }
}
