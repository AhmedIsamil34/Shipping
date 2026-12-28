using BL.Contracts;
using BL.Contracts.Shipment;
using BL.Contracts.Shipment.Shipment;
using BL.Mapping;
using BL.Services;
using BL.Services.Shipment;
using DAL;
using DAL.Contracts;
using DAL.Repositories;
using DAL.UserModels;
using Domins;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Net.Http.Headers;
using Ui.Services;
using UI.Services;

namespace UI
{
    public class RegisterServciesHelper()
    {
     
        public static void لRegisterServices(WebApplicationBuilder builder)
        {
            builder.Services.AddHttpClient("ApiClient", client =>
            {
                // Base URL will be configured in GenericApiClient constructor using appsettings.json
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });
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
            //builder.Services.AddScoped<IGenericRepository<TbShippingType>, DAL.Repositories.GenericRepository<TbShippingType>>();
            builder.Services.AddScoped<GenericApiClient>();
            builder.Services.AddScoped(
                typeof(IBaseService<,>),
                typeof(BaseService<,>));
            builder.Services.AddScoped<IShippingType, ShippingTypeService>();
            builder.Services.AddScoped<ICountry, CountryService>();
            builder.Services.AddScoped<ICity, CityService>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped(typeof(IViewRepository<>), typeof(ViewRepository<>));
            builder.Services.AddScoped<IPackgingTypes, ShipingPackgingService>();
            builder.Services.AddScoped<ISenderService, SenderService>();
            builder.Services.AddScoped<IReceiverService, ReceiverService>();

            builder.Services.AddScoped<IShipment, ShipmentService>();
            builder.Services.AddScoped<ITrackingNumberService, TrackingNumberService>();
            builder.Services.AddScoped<IRateCalculatorService, RateCalculatorService>();
            builder.Services.AddScoped<IPaymentMethods,PaymentMethodsService>();


        }
    }
}
