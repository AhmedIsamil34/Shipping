using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using DAL.Contracts;
using Domins;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class SenderService
     : BaseService<TbUserSender, UserSenderDto>, ISenderService
    {
        public SenderService(
            IGenericRepository<TbUserSender> repository,
            IMapper mapper,
            IUserService userService)
            : base(repository, mapper, userService)
        {
        }
    }
}
