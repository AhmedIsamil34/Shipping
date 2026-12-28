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
    public class PaymentMethodsService : BaseService<TbPaymentMethod, PaymentMethodDto>, IPaymentMethods
    {
        public PaymentMethodsService(IGenericRepository<TbPaymentMethod> repo, IMapper mapper,
             IUserService userService) : base(repo, mapper, userService)
        {

        }
    }
}
