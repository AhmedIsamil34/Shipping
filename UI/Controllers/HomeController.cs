using BL.Contracts;
using BL.Contracts.Shipment;
using BL.Dtos;
using DAL.Contracts;
using DAL.Repositories;
using Domins;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using UI.Models;

namespace UI.Controllers
{

    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IShippingType _IgenericRepository;
        private readonly IShipment _IGenericRepository;

        public HomeController(ILogger<HomeController> logger, IShippingType genericRepository, IShipment shipmentRepository)
        {
            _logger = logger;
            _IgenericRepository = genericRepository;
            _IGenericRepository = shipmentRepository;
        }
   
        private async Task TestShipment()
        {
            var testShipment = new ShipmentDto
            {
                Id = Guid.NewGuid(),
                ShipingDate = DateTime.UtcNow,
                DeliveryDate = DateTime.UtcNow.AddDays(5),

                SenderId = Guid.Empty,
                UserSender = new UserSenderDto
                {
                    Id = Guid.NewGuid(),
                    UserId = Guid.Parse("ab039bbf-f97d-4a1e-9ee5-b378ee0f716e"),
                    SenderName = "Ahmed Mohamed",
                    Email = "ahmed.sender@example.com",
                    Phone = "01023456789",
                    PostalCode = "11511",
                    Contact = "Ahmed Mohamed Contact",
                    OtherAddress = "Apartment 12, Building 8",
                    IsDefault = true,

                    // Cairo
                    CityId = Guid.Parse("CE868298-7D08-41C3-ACB9-15589377945D"),
                    Address = "15 Tahrir Street, Cairo"
                },

                ReceiverId = Guid.Empty,
                UserReceiver = new UserReceiverDto
                {
                    Id = Guid.NewGuid(),
                    UserId = Guid.Parse("ab039bbf-f97d-4a1e-9ee5-b378ee0f716e"),
                    ReceiverName = "Mohamed Ali",
                    Email = "mohamed.receiver@example.com",
                    Phone = "01156789012",
                    PostalCode = "21500",
                    Contact = "Mohamed Ali Contact",
                    OtherAddress = "Floor 3, Apartment 7",

                    // Giza
                    CityId = Guid.Parse("0ADF4600-0A32-44B6-9825-5A1C7761D3D2"),
                    Address = "22 Giza Street"
                },

                ShippingTypeId = Guid.Parse("fb15ee2d-160f-4802-9f69-16bbc379f006"),

                ShipingPackgingId = null,

                Width = 40.0,
                Height = 25.0,
                Weight = 8.5,
                Length = 50.0,

                PackageValue = 2500m,
                ShippingRate = 120.0m,

                PaymentMethodId = null,
                UserSubscriptionId = null,

                TrackingNumber = 10000002,
                ReferenceId = Guid.NewGuid()
            };

            await _IGenericRepository.Create(testShipment);
        }

        public async Task<IActionResult> Index()
        {
            await TestShipment();
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
