using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using DAL.Contracts;
using DAL.Migrations;

using Domins;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BL.Services
{
   
    public class RefreshTokenService : BaseService<TbRefreshTokens, RefreshTokenDto>,IRefreshToken
    {
        private readonly IGenericRepository<TbRefreshTokens> _repository;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        public RefreshTokenService(IGenericRepository<TbRefreshTokens> repository, IMapper mapper, IUserService userService)
            : base(repository, mapper,userService )
        {
            _repository=repository;
            _mapper=mapper;
            _userService = userService;
        }

        public async Task<RefreshTokenDto?> GetByTokenAsync(string token)
        {
            var refreshToken =   await _repository.GetFirstOrDefaultAsync(a => a.Token == token);
            return _mapper.Map<TbRefreshTokens, RefreshTokenDto>(refreshToken);

        }

        public async  Task<bool> Refresh(RefreshTokenDto RefreshTokenDto)
        {
            var listtoken = await _repository.GetListAsync(n => n.UserId == RefreshTokenDto.UserId && n.CurrentState == 1);
            foreach (var Token in listtoken)
            {
                 await _repository.ChangeStatusAsync(Token.Id, _userService.GetLoggedInUser(), 2);

            }
            var dbTokens = _mapper.Map<RefreshTokenDto, TbRefreshTokens>(RefreshTokenDto);
            await _repository.AddAsync(dbTokens);
            return true;

        }
        /*
        public async Task<bool> RevokeAsync(Guid tokenId)
        {
            // 1. Get refresh token from database
            var token = await _repository.GetByIdAsync(tokenId);

            // 2. Check if token exists and is active
            if (token == null || token.CurrentState != 1)
                return false;

            // 3. Convert UserId from string to Guid
            if (!Guid.TryParse(token.UserId, out var userId))
                return false;

            // 4. Change token status to revoked
            return await _repository.ChangeStatusAsync(
                tokenId,
                userId,
                2);
        }
        */
    }
}
