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
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using WebApi.Services;

namespace WebApi
{
    public class RegisterServciesHelper()
    {
        [Obsolete]
        public static void RegisterServices(WebApplicationBuilder builder)
        {
            
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
         .AddCookie(options =>
         {
             options.LoginPath = "/login";
             options.AccessDeniedPath = "/access-denied";
         });
            
            
            
            //maping
            builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

            // Add services to the container.
            //  builder.Services.AddControllersWithViews();
            builder.Services.AddControllers();

            builder.Services.AddDbContext<ShippingContext>(options =>
                      options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.User.RequireUniqueEmail = true;
            }).AddEntityFrameworkStores<ShippingContext>()
            .AddDefaultTokenProviders(); //هتحتاج Forgot Password وEmail Confirmation مستقبلًا.



            // JWT Authentication
            var jwtSecretKey = builder.Configuration["JwtSettings:SecretKey"];

            if (string.IsNullOrWhiteSpace(jwtSecretKey))
            {
                throw new InvalidOperationException("JWT SecretKey is not configured.");
            }

            var key = Encoding.UTF8.GetBytes(jwtSecretKey);

            builder.Services.AddAuthentication(options =>
            
            {
                /*
                لمستخدم دخل من غير Authentication.

السيرفر لازم يرد عليه بطريقة معينة.

مين اللي بيحدد الطريقة دي
            */
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };
            });
            
          
            builder.Services.AddAuthorization();

            //
            // Configure Serilog for logging
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.MSSqlServer(
                    connectionString: builder.Configuration.GetConnectionString("DefaultConnection"),
                    tableName: "Log",
                    autoCreateSqlTable: true)
                .CreateLogger();
            builder.Host.UseSerilog();
            // Generic Repository
            builder.Services.AddScoped(
                typeof(IGenericRepository<>),
                typeof(GenericRepository<>));

            // Generic Base Service
            builder.Services.AddScoped(
                typeof(IBaseService<,>),
                typeof(BaseService<,>));

            // Business Services
            builder.Services.AddScoped<IShippingType, ShippingTypeService>();
            builder.Services.AddScoped<ICountry, CountryService>();
            builder.Services.AddScoped<ICity, CityService>();

            // Refresh Token
            builder.Services.AddScoped<IRefreshToken, RefreshTokenService>();

            // User Service
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<IUserService, UserService>();

            // View Repository
            builder.Services.AddScoped(
                typeof(IViewRepository<>),
                typeof(ViewRepository<>));
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<ISenderService, SenderService>();
            builder.Services.AddScoped<IReceiverService, ReceiverService>();

            builder.Services.AddScoped<IShipment, ShipmentService>();
            builder.Services.AddScoped<ITrackingNumberService, TrackingNumberService>();
            builder.Services.AddScoped<IRateCalculatorService, RateCalculatorService>();
            builder.Services.AddScoped<IPaymentMethods, PaymentMethodsService>();

        }
    }
}
