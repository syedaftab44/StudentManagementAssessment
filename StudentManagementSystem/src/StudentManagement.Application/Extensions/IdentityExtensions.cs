using System.Security.Claims;

namespace StudentManagement.Application.Extensions;

public static class IdentityExtensions
{
    public static long GetUserIdFromClaim(this ClaimsPrincipal claimsPrincipal)
    {
        var subClaim = claimsPrincipal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

        return long.TryParse(subClaim?.Value, out var userId) ? userId : 2;

    }
}
