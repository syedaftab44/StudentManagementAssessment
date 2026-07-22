namespace StudentManagement.Application.DTOs;

/// <summary>
/// Data Transfer Object returned after a successful login.
/// </summary>
public class LoginResponseDto
{
    /// <summary>Gets or sets the JWT access token.</summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>Gets or sets the token expiry in UTC.</summary>
    public DateTime ExpiresAt { get; set; }
}
