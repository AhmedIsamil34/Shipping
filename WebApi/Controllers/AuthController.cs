using Azure;
using Azure.Core;
using BL.Contracts;
using BL.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;


namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ITokenService _tokenService;
        private readonly IRefreshToken _refreshTokenService;

        public AuthController(
            IUserService userService,
            ITokenService tokenService,
            IRefreshToken refreshTokenService)
        {
            _userService = userService;
            _tokenService = tokenService;
            _refreshTokenService = refreshTokenService;
        }


        // ============================================
        // Register
        // POST: api/Auth/register
        // ============================================

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(UserDto model)
        {
            var result = await _userService.RegisterAsync(model);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }


        // ============================================
        // Login
        // POST: api/Auth/login
        // ============================================





        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] UserDto model)
        {
            // 1. Validate user credentials
            var result = await _userService.LoginAsync(model);

            if (!result.Success)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "Invalid credentials"
                });
            }

            // 2. Get user data and claims
            var userData = await GetClaimsAsync(model.Email);
          //  var (claims, user) = await GetClims(request.Email);
            if (userData == null)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "User not found"
                });
            }

            // 2. Get user data and claims
           var claims = userData.Value.Claims;
            var user = userData.Value.User;
          
            // 3. Generate Access Token
            var accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(30);

            var accessToken = _tokenService.GenerateAccessToken(
                claims
               );

            // 4. Generate Refresh Token
            var refreshToken = _tokenService.GenerateRefreshToken();

            var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);

            // 5. Save Refresh Token in Database
            var refreshTokenDto = new RefreshTokenDto
            {
                Token = refreshToken,
                UserId = user.Id.ToString(),
                ExpiresAt = refreshTokenExpiresAt,
                CurrentState = 1
            };

            await _refreshTokenService.Refresh(refreshTokenDto);

            // 6. Save Refresh Token in HttpOnly Cookie
            Response.Cookies.Append(
                "RefreshToken",
                refreshToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = refreshTokenExpiresAt,
                    Path = "/"
                });

            // 7. Return response
            return Ok(new
            {
                Success = true,
                AccessToken = accessToken,
                AccessTokenExpiresAt = accessTokenExpiresAt
            });
        }

        // ============================================
        // Refresh Access Token
        // POST: api/Auth/refresh-access-token
        // ============================================


        [HttpPost("refresh-access-token")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshAccessToken(
            )
        {
            if (!Request.Cookies.TryGetValue(
       "RefreshToken",
       out var refreshToken))
            {
                return Unauthorized(new
                {
                    Message = "No refresh token found."
                });
            }
            // 1. Get Refresh Token from Database
            var token = await _refreshTokenService
                .GetByTokenAsync(refreshToken);

            if (token == null)
            {
                return Unauthorized(new
                {
                    Message = "Invalid refresh token."
                });
            }

            // 2. Check if Refresh Token is active
            if (token.CurrentState != 1)
            {
                return Unauthorized(new
                {
                    Message = "Refresh token is revoked."
                });
            }

            // 3. Check expiration
            if (token.ExpiresAt <= DateTime.UtcNow)
            {
                return Unauthorized(new
                {
                    Message = "Refresh token has expired."
                });
            }

            // 4. Get User by ID
            var user = await _userService.GetUserByIdAsync(
                token.UserId.ToString());

            if (user == null)
            {
                return Unauthorized(new
                {
                    Message = "User not found."
                });
            }

            // 5. Get User Claims and Roles
            var claimsResult = await GetClimsById(token.UserId);

            if (claimsResult == null)
            {
                return Unauthorized(new
                {
                    Message = "Unable to generate user claims."
                });
            }

            

            // 6. Generate New Access Token
            var newAccessToken = _tokenService
                .GenerateAccessToken(claimsResult);

            return Ok(new
            {
                AccessToken = newAccessToken,
           
            });
        }

        // ============================================
        // Refresh Refresh Token
        // POST: api/Auth/refresh-refresh-token
        // ============================================

        [HttpPost("refresh-refresh-token")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshRefreshToken(
            )
        {
            if (!Request.Cookies.TryGetValue(
     "RefreshToken",
     out var refreshToken))
            {
                return Unauthorized(new
                {
                    Message = "No refresh token found."
                });
            }
            // Get old Refresh Token
            var token =
            await _refreshTokenService
                .GetByTokenAsync(refreshToken);


            if (token == null)
            {
                return Unauthorized(new
                {
                    Message = "Invalid refresh token."
                });
            }


            // Check status
            if (token.CurrentState != 1)
            {
                return Unauthorized(new
                {
                    Message = "Refresh token is revoked."
                });
            }


            // Check expiration
            if (token.ExpiresAt <= DateTime.UtcNow)
            {
                return Unauthorized(new
                {
                    Message = "Refresh token has expired."
                });
            }


            // Create new Refresh Token
            var newRefreshToken =
                _tokenService.GenerateRefreshToken();


            var newRefreshTokenDto = new RefreshTokenDto
            {
                Token = newRefreshToken,
                UserId = token.UserId,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CurrentState = 1
            };


            // Revoke old token
            await _refreshTokenService.Refresh(
                newRefreshTokenDto);


            return Ok(new
            {
                RefreshToken = newRefreshToken,
                RefreshTokenExpiresAt =
                    newRefreshTokenDto.ExpiresAt
            });
        }

        /*
        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            if (Request.Cookies.TryGetValue(
                "RefreshToken",
                out var refreshToken))
            {
                var token = await _refreshTokenService
                    .GetByTokenAsync(refreshToken);

                if (token != null && token.CurrentState == 1)
                {
                    await _refreshTokenService.Refresh(token.Id);
                }
            }

            Response.Cookies.Delete(
                "RefreshToken",
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Path = "/"
                });

            return Ok(new
            {
                Success = true,
                Message = "Logged out successfully."
            });
        }
        */

        private async Task<(Claim[] Claims, UserDto User)?>
    GetClaimsAsync(string email)
        {
            var user = await _userService.GetUserByEmailAsync(email);

            if (user == null)
                return null;

            var roles = await _userService.GetUserRolesAsync(
                user.Id.ToString());

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Email),
        new Claim(JwtRegisteredClaimNames.Email, user.Email)
    };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            return (claims.ToArray(), user);
        }

        async Task<Claim[]> GetClimsById(string userId)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            var roles = await _userService.GetUserRolesAsync(
                user.Id.ToString());
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Email),
        new Claim(JwtRegisteredClaimNames.Email, user.Email)
    };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            return (claims.ToArray());
        }

    }
}