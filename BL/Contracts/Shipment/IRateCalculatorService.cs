using BL.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Shipment.Shipment
{
    public interface IRateCalculatorService
    {
        Task <decimal> CalculateAsync(ShipmentDto shipment);
    }
}
