using BL.Contracts;
using BL.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ui.Models;
using Ui.Services;

namespace UI.Controllers { 
     public class AccountController : Controller
{
    IUserService _userService;
    private readonly GenericApiClient _apiClient;
    public AccountController(IUserService userService, GenericApiClient apiClient)
    {
        _userService = userService;
        _apiClient = apiClient;
    }
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto user)
    {
        var result = await _userService.LoginAsync(user);
        if (result.Success)
        {
            // Call the login API using the generic client
            LoginApiModel apiResult = await _apiClient.PostAsync<LoginApiModel>("api/auth/login", user);

            if (apiResult == null)
            {
                ModelState.AddModelError(string.Empty, "API error: Unable to process login.");
                return View(user);
            }

            var accessToken = apiResult?.AccessToken.ToString();

            if (string.IsNullOrEmpty(accessToken))
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View(user);
            }
            // Store the access token in the cookie (for subsequent requests)
            Response.Cookies.Append("AccessToken", accessToken, new CookieOptions
            {
                HttpOnly = false,
                Secure = true,
                Expires = DateTime.UtcNow.AddMinutes(15)  // Adjust token expiry based on your needs
            });
                var dbUser = await _userService.GetUserByEmailAsync(user.Email);

                if (dbUser.Role.ToLower() == "admin")
                    return RedirectToRoute(new { area = "admin", controller = "Home", action = "Index" });
                else
                    return RedirectToRoute(new { controller = "Home", action = "Index" });
         
        }
        else
            return View();
    }
    
        
        
        // =========================================
        // Register - GET
        // =========================================

        [HttpGet]
            public IActionResult Register()
            {
                return View();
            }


            // =========================================
            // Register - POST
            // =========================================

            [HttpPost]
            [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> Register(UserDto model)
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var result = await _userService.RegisterAsync(model);

                if (!result.Success)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            error);
                    }

                    return View(model);
                }

                TempData["SuccessMessage"] = "Account created successfully.";

                return RedirectToAction(nameof(Login));
            }
}
}

    /*
{
    [Authorize]
    public class AccountController : Controller
    
        {
            private readonly IUserService _userService;
       


        public AccountController(IUserService userService)
            {
                _userService = userService;
            }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
 
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UserDto user)
        {
            var result = await _userService.LoginAsync(user);
            if (result.Success)
                return RedirectToRoute(new { area = "admin", controller = "Home", action = "Index" });
            else
                return View();
        }
        */
/*
// =========================================
// Register - GET
// =========================================

[HttpGet]
    public IActionResult Register()
    {
        return View();
    }


    // =========================================
    // Register - POST
    // =========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(UserDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _userService.RegisterAsync(model);

        if (!result.Success)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error);
            }

            return View(model);
        }

        TempData["SuccessMessage"] = "Account created successfully.";

        return RedirectToAction(nameof(Login));
    }


    // =========================================
    // Login - GET
    // =========================================

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        var model = new UserDto
        {
            ReturnUrl = returnUrl
        };

        return View(model);
    }


    // =========================================
    // Login - POST
    // =========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(UserDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _userService.LoginAsync(model);

        if (!result.Success)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error);
            }

            return View(model);
        }

        // Return user to the page he originally requested
        if (!string.IsNullOrEmpty(model.ReturnUrl)
            && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Home");
    }


    // =========================================
    // Logout
    // =========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _userService.LogoutAsync();

        return RedirectToAction(nameof(Login));
    }


    // =========================================
    // Get User By Id
    // =========================================

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetUserById(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return BadRequest();
        }

        var user = await _userService.GetUserByIdAsync(id);

        if (user == null)
        {
            return NotFound();
        }

        return View(user);
    }


    // =========================================
    // Get All Users
    // =========================================

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Users()
    {
        var users = await _userService.GetAllUsersAsync();

        return View(users);
*/