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
    public class ShippingTypeService : BaseService<TbShippingType, ShippingTypeDto>, IShippingType
    {
      
        public ShippingTypeService(IGenericRepository<TbShippingType> repository, IMapper mapper,IUserService userService) : base(repository, mapper,userService)
        {

       
        }
    }
}
