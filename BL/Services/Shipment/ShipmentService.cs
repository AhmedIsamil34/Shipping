using AutoMapper;
using BL.Contracts;
using BL.Contracts.Shipment;
using BL.Contracts.Shipment.Shipment;
using BL.Dtos;
using DAL.Contracts;
using Domins;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Shipment
{
    public class ShipmentService
     : BaseService<TbShipment, ShipmentDto>, IShipment
    {
        ISenderService _senderService;
        IReceiverService _receiverService;
        IRateCalculatorService _rateCalculatorService;
        ITrackingNumberService _trackingNumberService;
        public ShipmentService(
            IGenericRepository<TbShipment> repository,
            IMapper mapper,
            IUserService userService,
            ISenderService senderService,
            IReceiverService receiverService,
            IRateCalculatorService rateCalculatorService,
            ITrackingNumberService trackingNumberService)
            : base(repository, mapper, userService)
        {
            _senderService = senderService;
            _receiverService = receiverService;
            _rateCalculatorService = rateCalculatorService;
            _trackingNumberService = trackingNumberService;
        }

        public async Task Create(ShipmentDto dto)
        {
            try
            {

                //  Generate Tracking Number
                dto.TrackingNumber = await _trackingNumberService.CreateAsync();

                // calculate date
                dto.ShippingRate = await _rateCalculatorService.CalculateAsync(dto);
                // save sender

                if (dto.SenderId == Guid.Empty)
                {
                    var senderResult =
                        await _senderService.Add(dto.UserSender);

                    if (!senderResult.Success)
                        throw new Exception("Failed to save Sender.");

                    dto.SenderId = senderResult.Id;
                }

                // Save Receiver
                if (dto.ReceiverId == Guid.Empty)
                {
                    var receiverResult =
                        await _receiverService.Add(dto.UserReceiver);

                    if (!receiverResult.Success)
                        throw new Exception("Failed to save Receiver.");

                    dto.ReceiverId = receiverResult.Id;
                }


               await  this.AddAsync(dto);
            }

            catch (Exception ex)
            {      
                
            }
            // save shipment

        }

      
    }
}

