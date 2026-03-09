using AuthACAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AuthACAPI.Controllers
{
    public static class AccountEndPoint
    {
        public static IEndpointRouteBuilder MapEndPoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/accountttt", GetUserProfile);
            return app;
        }

        [Authorize]
        private static async Task<IResult> GetUserProfile(ClaimsPrincipal User , UserManager<AppUser> userManager)
        {
            var id = User.Claims.FirstOrDefault(c => c.Type == "UserID").Value;
            var user =await userManager.FindByIdAsync(id);
            return Results.Ok(new { user.Id, user.FullName, user.Email });
        }
    }
}
