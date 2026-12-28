using BL.Contracts.Shipment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Shipment
{
    public class TrackingNumberService : ITrackingNumberService
    {
        public async Task<double> CreateAsync()
        {
            // Generate tracking number

            return 123456789;
        }
    }
}
