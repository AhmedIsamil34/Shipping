using BL.Dtos;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domins;
namespace BL.Contracts
{
     public interface   ICity :IBaseService<TbCity, CityDto>
    
    {
        Task<List<CityDto>> GetAllCititesAsync();

    }
}
