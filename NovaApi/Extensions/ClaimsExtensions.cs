using System.Security.Claims;

namespace NovaApi.Extensions
{
    public static class ClaimsExtensions
    {
        public static string GetUserName(this ClaimsPrincipal user)
        {
            return user?.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
        }

        public static string GetUserNameAlternative(this ClaimsPrincipal user)
        {
            return user?.Identity?.Name ?? string.Empty;
        }
    }
}
