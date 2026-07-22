using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StudentManagement.Application.Common;
using StudentManagement.Application.DTOs;
using StudentManagement.Application.Exceptions;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;
using StudentManagement.Domain.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentManagement.Application.Services;

public class AuthService(
    IRepository<User> userRepository,
    IConfiguration configuration) : IAuthService
{
    private readonly JwtSettings jwtSettings = configuration.GetSection("JWT").Get<JwtSettings>()!;

    public async Task<TokenResponseModel> LoginAsync(LoginRequestDto loginRequest)
    {
        var user = await userRepository.AsQueryable()
           .Where(x => x.Username == loginRequest.Username && x.IsActive)
           .FirstOrDefaultAsync();

        if (user == null || !IsPasswordValid(loginRequest.Password, user.PasswordHash))
            throw new BadRequestException("Invalid username or password");

        var token = GenerateJWTToken(user);

        return new TokenResponseModel
        {
            AccessToken = token,
        };
    }

    private static bool IsPasswordValid(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }

    private string GenerateJWTToken(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Username),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings.SecurityKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtSettings.Issuer,
            audience: jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(jwtSettings.ExpiryInMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

}
