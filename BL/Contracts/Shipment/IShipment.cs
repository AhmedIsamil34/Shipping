using BL.Dtos;
using Domins;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Shipment
{

    public interface IShipment : IBaseService<TbShipment, ShipmentDto>
    {
        public  Task Create(ShipmentDto dto);
    }
}
