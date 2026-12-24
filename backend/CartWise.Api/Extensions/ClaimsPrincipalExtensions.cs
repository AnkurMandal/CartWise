using System.Security.Claims;

namespace CartWise.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Reads the user id from the token. Always use this instead of an id sent by the client,
    /// so users can only reach their own data. Call it only from [Authorize] endpoints.
    /// </summary>
    public static int GetUserId(this ClaimsPrincipal user) => int.Parse(user.FindFirstValue("sub")!);
}
