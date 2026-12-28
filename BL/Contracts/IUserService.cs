using BL.Dtos;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts
{
   public interface IUserService
    {
        Task<UserResultDto> RegisterAsync(UserDto model);

        Task<UserResultDto> LoginAsync(LoginDto model);

        Task LogoutAsync();

        Task<UserDto?> GetUserByIdAsync(string id);
        Task<UserDto?> GetUserByEmailAsync(string Email);
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Guid GetLoggedInUser();
        Task<IList<string>> GetUserRolesAsync(string userId);
    }
}
