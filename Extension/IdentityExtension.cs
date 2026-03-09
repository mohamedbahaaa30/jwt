using AuthACAPI.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace AuthACAPI.Extension
{
    public static class IdentityExtension
    {
        public static IServiceCollection ConfigureIdentityOptions(this IServiceCollection services)
        {

            //configure identity options
            services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                //uniqe email
                options.User.RequireUniqueEmail = true;
            });

            return services;
        }

        public static IServiceCollection AddIdentityAuth(this IServiceCollection services,IConfiguration config)
        {
            // add authentication services
            services.AddAuthentication(x =>
            {
                //x.DefaultAuthenticateScheme = "Bearer"; // so it check the authentication of each request to deny any unauthenticated request
                //x.DefaultChallengeScheme = "Bearer"; // when the user try to access a resource that require authentication but he is not authenticated it will challenge him to authenticate himself
                x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(y =>
            {
                y.SaveToken = false;
                y.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                        config["AppSetting:JWTSecret"]!)
                    )
                };
            });
            //all the endpoints will require authentication by default unless we specify [AllowAnonymous]
            services.AddAuthorization(options =>
            {
                options.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
                    .RequireAuthenticatedUser()
                    .Build();

            });

            return services;
        }
    }
}
