using AuthACAPI.Models;
using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;

namespace AuthACAPI.Controllers
{
    public static class IdentityUserEndPoints
    {
        public static IEndpointRouteBuilder MapIdentityUserEndPoints(this IEndpointRouteBuilder app)
        {
            app.MapPost("/register2", AddUesr);
            app.MapPost("/login2", SignIn);
            return app;
        }
        [AllowAnonymous]
        private static async Task<IResult> AddUesr(
            UserManager<AppUser> userManager,
            [FromBody] UserDto user)
        {
            AppUser newUser = new AppUser
            {
                Email = user.Email,
                UserName = user.FullName
            };

            var result = await userManager.CreateAsync(newUser, user.Password);
            await userManager.AddToRoleAsync(newUser, user.Role);// add the user to the specified role relation M:M
            if (result.Succeeded)
            {
                return Results.Ok(newUser);
            }
            else
            {
                return Results.BadRequest(result);

            }
        }
        [AllowAnonymous]
        private static async Task<IResult> SignIn(
                        UserManager<AppUser> UserManager,
                        [FromBody] UserDto request,
                        IOptions<AppSetting> App )
        {
            var existingUser = await UserManager.FindByEmailAsync(request.Email);
            var role =await UserManager.GetRolesAsync(existingUser);
            if (existingUser != null && await UserManager.CheckPasswordAsync(existingUser, request.Password))
            {
                //create token
                var sk = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(App.Value.JWTSecret)
                    );
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                   {
               new Claim("UserID",existingUser.Id),
               new Claim(ClaimTypes.Role,role.First())
                   }),
                    Expires = DateTime.UtcNow.AddMinutes(7),
                    SigningCredentials = new SigningCredentials
                        (sk, SecurityAlgorithms.HmacSha256Signature)
                };
                var tokenHandler = new JwtSecurityTokenHandler();
                var securityToken = tokenHandler.CreateToken(tokenDescriptor);// create token object based on the token descriptor
                var token = tokenHandler.WriteToken(securityToken); //string the token 
                return Results.Ok(new { Token = token });
            }
            else
            {
                return Results.BadRequest("Invalid email or password");
            }
        }
    }
    public class UserDto
    {
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }    

    }
}
