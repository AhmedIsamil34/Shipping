
using BL.Contracts;
using BL.Dtos;
using Domins;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WebApi.Models;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitiesControllerController : ControllerBase
    {
        private readonly ICity _City;
        private readonly ILogger<CitiesControllerController> _logger;

        public CitiesControllerController(
            ICity CityCity,
            ILogger<CitiesControllerController> logger)
        {
            _City = CityCity;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _City.GetAllAsync();

                return Ok(
                    ApiResponse<List<CityDto>>
                        .SuccessResponse(
                            data,
                            " Cities retrieved successfully."
                        )
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving all countries."
                );

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    ApiResponse<List<CityDto>>
                        .FailResponse(
                            "An unexpected error occurred while retrieving countries."
                        )
                );
            }
        }

   
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var data = await _City.GetByIdAsync(id);

                if (data == null)
                {
                    return NotFound(
                        ApiResponse<CityDto>
                            .FailResponse("City not found.")
                    );
                }

                return Ok(
                    ApiResponse<CityDto>
                        .SuccessResponse(
                            data,
                            "City retrieved successfully."
                        )
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving City with ID: {Id}",
                    id
                );

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    ApiResponse<CityDto>
                        .FailResponse(
                            "An unexpected error occurred while retrieving City."
                        )
                );
            }
        }
    }
}
