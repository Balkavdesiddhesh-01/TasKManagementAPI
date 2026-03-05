using System.Security.Claims;

namespace TasKManagementAPI.Extentions
{
    public static class ClaimsPrincipaleExtensions
    {
        public static int GetUserId(this ClaimsPrincipal user)
        {
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)
                            ?? user.FindFirst("sub");

            if(userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                throw new UnauthorizedAccessException("user ID Not found in token");
            }

            return userId;
        }


    }
}
