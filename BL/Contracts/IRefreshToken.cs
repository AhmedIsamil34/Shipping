
using BL.Dtos;
using DAL.Migrations;

using Domins;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts
{
    public interface IRefreshToken : IBaseService<TbRefreshTokens, RefreshTokenDto>
    {
        public Task<RefreshTokenDto?> GetByTokenAsync(string token);

        public Task<bool> Refresh(RefreshTokenDto RefreshTokenDto);
    }
}
