using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using DAL.Contracts;
using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class ShippingTypeService : BaseService<TbShippingType, ShippingTypeDto>, IShippingType
    {
        private readonly IMapper _mapper;
        public ShippingTypeService(IGenericRepository<TbShippingType> repository, IMapper mapper) : base(repository, mapper)
        {

            _mapper = mapper;
        }
    }
}
