using BL.Contracts;
using BL.Mapping;
using BL.Services;

using DAL;
using DAL.Contracts;
using DAL.Repositories;
using DAL.UserModels;
using Domins;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using UI.Services;

namespace UI
{
    public class RegisterServciesHelper()
    {
        [Obsolete]
        public static void لRegisterServices(WebApplicationBuilder builder)
        {
            //#1
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
         .AddCookie(options =>
         {
             options.LoginPath = "/login";
             options.AccessDeniedPath = "/access-denied";
         });
            //maping
            builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
       
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            //#2
            builder.Services.AddDbContext<ShippingContext>(options =>
                      options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            //#3
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.User.RequireUniqueEmail = true;
            }).AddEntityFrameworkStores<ShippingContext>()
            .AddDefaultTokenProviders(); ;

            //#4
            builder.Services.AddAuthorization();

            // Configure Serilog for logging
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.MSSqlServer(
                    connectionString: builder.Configuration.GetConnectionString("DefaultConnection"),
                    tableName: "Log",
                    autoCreateSqlTable: true)
                .CreateLogger();
            builder.Host.UseSerilog();
            builder.Services.AddScoped(
                typeof(IGenericRepository<>),
                typeof(GenericRepository<>));

            builder.Services.AddScoped(
                typeof(IBaseService<,>),
                typeof(BaseService<,>));
            builder.Services.AddScoped<IShippingType, ShippingTypeService>();
            builder.Services.AddScoped<ICountry, CountryService>();
            builder.Services.AddScoped<ICity, CityService>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped(typeof(IViewRepository<>), typeof(ViewRepository<>));


        }
    }
}
