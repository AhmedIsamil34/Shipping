using BL.Contracts;
using BL.Mapping;
using BL.Services;

using DAL;
using DAL.Contracts;
using DAL.Repositories;
using DAL.UserModels;
using Domains;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace UI
{
    public class RegisterServciesHelper()
    {
        [Obsolete]
        public static void RegisterServices(WebApplicationBuilder builder)
        {

            //maping
            builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
       
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<ShippingContext>(options =>
                      options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.User.RequireUniqueEmail = true;
            }).AddEntityFrameworkStores<ShippingContext>();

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


        }
    }
}
