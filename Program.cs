using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using releng.Areas.Identity.Data;
using releng.Authorization;
using releng.Data;
using releng.Models;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<relengContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("relengContext") ?? throw new InvalidOperationException("Connection string 'relengContext' not found.")));

builder.Services.AddDefaultIdentity<User>(
    options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<relengContext>();



// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

//// Authorization handlers.
//builder.Services.AddScoped<IAuthorizationHandler,
//                      ContactIsOwnerAuthorizationHandler>();

//builder.Services.AddSingleton<IAuthorizationHandler,
//                      ContactAdministratorsAuthorizationHandler>();

//builder.Services.AddSingleton<IAuthorizationHandler,
//                      ContactManagerAuthorizationHandler>();

//builder.Services.AddAuthorization();
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuer = true,
//            ValidIssuer = AuthOptions.ISSUER,
//            ValidateAudience = true,
//            ValidAudience = AuthOptions.AUDIENCE,
//            ValidateLifetime = true,
//            IssuerSigningKey = AuthOptions.GetSymmetricSecurityKey(),
//            ValidateIssuerSigningKey = true
//        };
//    });
var app = builder.Build();

//app.UseAuthentication();
//app.UseAuthorization();

//app.Map("/data", [Authorize] () => new { message = "Hello World!" });

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    SeedData.Initialize(services);

    //var context = services.GetRequiredService<relengContext>();
    //context.Database.Migrate();
    //var testUserPw = builder.Configuration.GetValue<string>("SeedUserPW");

    //await SeedData.Initialize(services, testUserPw);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

app.Run();