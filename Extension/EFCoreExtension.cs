using AuthACAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthACAPI.Extension
{
    public static class EFCoreExtension
    {
        public static IServiceCollection ConfigureEFCore(this IServiceCollection services, IConfiguration config)
        {

            services.AddDbContext<AppDbContext>(options =>
                    options.UseSqlServer(config.GetConnectionString("DefaultConnection")));
            //add identity services
            services.AddIdentityApiEndpoints<AppUser>()
                    .AddRoles<IdentityRole >()
                    .AddEntityFrameworkStores<AppDbContext>();
            return services;
        }
    }
}
