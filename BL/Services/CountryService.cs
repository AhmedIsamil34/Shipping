using BL.Contracts;
using BL.Dtos;
using DAL.Contracts;
using Domins;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
namespace BL.Services
{
   
    public class CountryService : BaseService<TbCountry, CountryDto>,ICountry
    {
        public CountryService(IGenericRepository<TbCountry> repository, IMapper mapper, IUserService userService)
            : base(repository, mapper,userService )
        {

          
        }
    }
}
