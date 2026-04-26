using System.Security.Claims;

namespace ExaminationSystem.Helpers
{
    public static class ClaimsHelper
    {
        public static int GetProfileId(ClaimsPrincipal user)
        {
            var claim = user.FindFirst("profileId")?.Value;
            return int.TryParse(claim, out var id) ? id : 0;
        }

        public static string GetUserId(ClaimsPrincipal user)
            => user.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value ?? "";

        public static bool IsInstructor(ClaimsPrincipal user)
            => user.IsInRole("Instructor");

        public static bool IsStudent(ClaimsPrincipal user)
            => user.IsInRole("Student");
    }
}