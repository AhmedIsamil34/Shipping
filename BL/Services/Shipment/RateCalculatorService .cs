using BL.Contracts.Shipment.Shipment;
using BL.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BL.Contracts.Shipment;
using BL.Dtos;
namespace BL.Services.Shipment
{
    public class RateCalculatorService : IRateCalculatorService
    {
      

        public Task<decimal> CalculateAsync(ShipmentDto shipment)
        {
            return Task.FromResult(4545m);
        }
    }
}