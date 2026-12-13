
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
    public class CountriesControllerController : ControllerBase
    {
        private readonly ICountry _Country;
        private readonly ILogger<CountriesControllerController> _logger;

        public CountriesControllerController(
            ICountry countryCountry,
            ILogger<CountriesControllerController> logger)
        {
            _Country = countryCountry;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _Country.GetAllAsync();

                return Ok(
                    ApiResponse<List<CountryDto>>
                        .SuccessResponse(
                            data,
                            "Countries retrieved successfully."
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
                    ApiResponse<List<CountryDto>>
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
                var data = await _Country.GetByIdAsync(id);

                if (data == null)
                {
                    return NotFound(
                        ApiResponse<CountryDto>
                            .FailResponse("Country not found.")
                    );
                }

                return Ok(
                    ApiResponse<CountryDto>
                        .SuccessResponse(
                            data,
                            "Country retrieved successfully."
                        )
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving country with ID: {Id}",
                    id
                );

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    ApiResponse<CountryDto>
                        .FailResponse(
                            "An unexpected error occurred while retrieving country."
                        )
                );
            }
        }
    }
}
