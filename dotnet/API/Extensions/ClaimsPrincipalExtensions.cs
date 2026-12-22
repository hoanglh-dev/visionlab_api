using System.Security.Claims;

namespace API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static (string UserId, string Name, bool IsAdmin) CurrentUser(this ClaimsPrincipal user) =>
            (
                user.FindFirst("userid")?.Value ?? string.Empty,
                user.FindFirst("name")?.Value ?? "Anonymous",
                user.FindFirst("role")?.Value == "Admin"
            );
    }
}
