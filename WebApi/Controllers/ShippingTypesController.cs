
using BL.Contracts;
using BL.Dtos;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using Microsoft.Extensions.Logging;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShippingTypesController : ControllerBase
    {
        private readonly IShippingType _shippingType;
        private readonly ILogger<ShippingTypesController> _logger;

        public ShippingTypesController(
            IShippingType shippingType,
            ILogger<ShippingTypesController> logger)
        {
            _shippingType = shippingType;
            _logger = logger;
        }

        // GET: api/ShippingTypes
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _shippingType.GetAllAsync();

                return Ok(
                    ApiResponse<List<ShippingTypeDto>>
                        .SuccessResponse(
                            data,
                            "Shipping types retrieved successfully."
                        )
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving all shipping types."
                );

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    ApiResponse<List<ShippingTypeDto>>
                        .FailResponse(
                            "An unexpected error occurred while retrieving shipping types."
                        )
                );
            }
        }

        // GET: api/ShippingTypes/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var data = await _shippingType.GetByIdAsync(id);

                if (data == null)
                {
                    return NotFound(
                        ApiResponse<ShippingTypeDto>
                            .FailResponse("Shipping type not found.")
                    );
                }

                return Ok(
                    ApiResponse<ShippingTypeDto>
                        .SuccessResponse(
                            data,
                            "Shipping type retrieved successfully."
                        )
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving shipping type with ID: {Id}",
                    id
                );

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    ApiResponse<ShippingTypeDto>
                        .FailResponse(
                            "An unexpected error occurred while retrieving shipping type."
                        )
                );
            }
        }
    }
}
