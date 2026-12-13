using BL.Contracts;
using BL.Dtos;
using DAL.UserModels;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.Extensions.Logging;

namespace WebApi.Services
{
 
    public class UserService : IUserService
    {
            private readonly UserManager<ApplicationUser> _userManager;
            private readonly SignInManager<ApplicationUser> _signInManager;
            private readonly IHttpContextAccessor _httpContextAccessor;
            private readonly ILogger<UserService> _logger;

            public UserService(
                UserManager<ApplicationUser> userManager,
                SignInManager<ApplicationUser> signInManager,
                IHttpContextAccessor httpContextAccessor,
                ILogger<UserService> logger)
            {
                _userManager = userManager;
                _signInManager = signInManager;
                _httpContextAccessor = httpContextAccessor;
                _logger = logger;
            }

            // =========================================
            // Register
            // =========================================

            public async Task<UserResultDto> RegisterAsync(UserDto model)
            {
                try
                {
                    var user = new ApplicationUser
                    {
                        UserName = model.Email,
                        Email = model.Email
                    };

                    var result = await _userManager.CreateAsync(
                        user,
                        model.Password);

                    if (!result.Succeeded)
                    {
                        return new UserResultDto
                        {
                            Success = false,
                            Errors = result.Errors
                                .Select(x => x.Description)
                                .ToList()
                        };
                    }

                    return new UserResultDto
                    {
                        Success = true,
                        Errors = []
                    };
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error occurred while registering user with email {Email}",
                        model.Email);

                    return new UserResultDto
                    {
                        Success = false,
                        Errors = ["An unexpected error occurred."]
                    };
                }
            }


            // =========================================
            // Login
            // =========================================

            public async Task<UserResultDto> LoginAsync(UserDto model)
            {
                try
                {
                    var result = await _signInManager.PasswordSignInAsync(
                        model.Email,
                        model.Password,
                        isPersistent: false,
                        lockoutOnFailure: true);

                    if (!result.Succeeded)
                    {
                        return new UserResultDto
                        {
                            Success = false,
                            Errors = ["Invalid email or password."]
                        };
                    }

                    return new UserResultDto
                    {
                        Success = true,
                        Errors = []
                    };
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error occurred while logging in user with email {Email}",
                        model.Email);

                    return new UserResultDto
                    {
                        Success = false,
                        Errors = ["An unexpected error occurred."]
                    };
                }
            }


            // =========================================
            // Logout
            // =========================================

            public async Task LogoutAsync()
            {
                try
                {
                    await _signInManager.SignOutAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error occurred while logging out user.");

                    throw;
                }
            }


            // =========================================
            // Get User By Id
            // =========================================

            public async Task<UserDto?> GetUserByIdAsync(string id)
            {
                try
                {
                    var user = await _userManager.FindByIdAsync(id);

                    if (user == null)
                        return null;

                    return new UserDto
                    {
                        Id = Guid.Parse(user.Id),
                        Email = user.Email ?? string.Empty
                    };
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error occurred while getting user with Id {UserId}",
                        id);

                    throw;
                }
            }


            // =========================================
            // Get All Users
            // =========================================

            public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
            {
                try
                {
                    var users = _userManager.Users;

                    return users
                        .Select(u => new UserDto
                        {
                            Id = Guid.Parse(u.Id),
                            Email = u.Email ?? string.Empty
                        })
                        .ToList();
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error occurred while getting all users.");

                    throw;
                }
            }


            // =========================================
            // Get Logged In User
            // =========================================

            public Guid GetLoggedInUser()
            {
                try
                {
                    var userId = _httpContextAccessor
                        .HttpContext?
                        .User?
                        .FindFirstValue(ClaimTypes.NameIdentifier);

                    if (string.IsNullOrEmpty(userId))
                    {
                        return Guid.Empty;
                    }

                    return Guid.Parse(userId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error occurred while getting logged in user.");

                    return Guid.Empty;
                }
            }

        public  async Task<UserDto?> GetUserByEmailAsync(string Email)
        {

            try
            {
                var user = await _userManager.FindByEmailAsync(Email);

                if (user == null)
                    return null;

                return new UserDto
                {
                    Id = Guid.Parse(user.Id),
                    Email = user.Email ?? string.Empty
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error occurred while getting user with Email{Email}",
                   Email );

                throw;
            }
            // throw new NotImplementedException();
        }

        public async Task<IList<string>> GetUserRolesAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return new List<string>();

            return await _userManager.GetRolesAsync(user);
        }
    }
    }