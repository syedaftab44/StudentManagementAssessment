using StudentManagement.Application.DTOs;

namespace StudentManagement.Application.Interfaces;


public interface IAuthService
{
    Task<TokenResponseModel> LoginAsync(LoginRequestDto loginRequest);
}
