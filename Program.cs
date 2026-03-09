using AuthACAPI.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using AuthACAPI.Extension;
using AuthACAPI.Controllers;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


//add db context
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//add end point q//add endpoint for identity without api

//i perfer this 


builder.Services.ConfigureSwagger()
                .ConfigureEFCore(builder.Configuration)
                .AddIdentityAuth(builder.Configuration)
                .ConfigureIdentityOptions();

builder.Services.Configure<AppSetting>(builder.Configuration.GetSection("AppSetting")); // bring the value from json file and bind it to the class AppSetting and
                                                                                        // add it to the service collection so we can inject it in the controller and stored as ioption<appsetting>

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.ConfigureSwagger();

app.UseCors();//cross origin resource sharing =>has the whitelist,  prevent any request from different domain or different portnumber 

app.UseAuthentication();// read token and check the expiration and issuer and audiance

app.UseAuthorization();

app.MapControllers();

//add routes for endpoints
app
    .MapGroup("/api")
    .MapIdentityApi<AppUser>();


app.MapGroup("/api")
   .MapIdentityUserEndPoints();

app.MapGroup("/api")
   .MapEndPoint();


app.Run();


