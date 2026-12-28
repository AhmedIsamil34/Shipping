using BL.Contracts;
using BL.Mapping;
using BL.Services;

using DAL;
using DAL.Contracts;
using DAL.Repositories;
using DAL.UserModels;
using Domins;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Net.Http.Headers;
using Ui.Services;
using UI;
using UI.Services;


var builder = WebApplication.CreateBuilder(args);



RegisterServciesHelper.لRegisterServices(builder);
builder.Services.AddHttpClient("WebApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:7153;http://localhost:5023");
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(
              name: "admin",
              pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var userManager =
        services.GetRequiredService<UserManager<ApplicationUser>>();

    var roleManager =
        services.GetRequiredService<RoleManager<IdentityRole>>();

    var dbContext =
        services.GetRequiredService<ShippingContext>();

    await dbContext.Database.MigrateAsync();

   await ContextConfig.SeedDataAsync(
        userManager,
       roleManager);
}

app.Run();
