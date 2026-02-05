using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentARideApi.Common.Models;
using RentARideApplication.Common.Models;
using RentARideApplication.DTOs.Rental;
using RentARideApplication.Services;

namespace RentARideApi.Controllers
{
    [ApiController]
    [Route("rentals")]
    [Authorize]
    public class RentalsController : ControllerBase
    {
        private readonly IRentalService _rentalService;

        public RentalsController(IRentalService rentalService)
        {
            _rentalService = rentalService;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<int>>> Book(CreateRentalRequest request)
        {
             var result = await _rentalService.BookRentalAsync(request);
             if (!result.IsSuccess) return BadRequest(new ApiResponse<object>(false, result.ErrorMessage!));
             return Ok(new ApiResponse<int>(true, "Rental booked successfully", result.Data));
        }

        [HttpGet("my-history")]
        public async Task<ActionResult<ApiResponse<PaginatedList<RentalDto>>>> GetHistory([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
             var result = await _rentalService.GetMyHistoryAsync(page, pageSize);
             return Ok(new ApiResponse<PaginatedList<RentalDto>>(true, "Success", result.Data));
        }
    }
}
