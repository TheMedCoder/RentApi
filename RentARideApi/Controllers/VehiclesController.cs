using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentARideApi.Common.Models;
using RentARideApplication.Common.Models;
using RentARideApplication.DTOs.Vehicle;
using RentARideApplication.Services;

namespace RentARideApi.Controllers
{
    [ApiController]
    [Route("vehicles")]
    public class VehiclesController : ControllerBase
    {
        private readonly IVehicleService _vehicleService;

        public VehiclesController(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<int>>> Create(CreateVehicleRequest request)
        {
             var result = await _vehicleService.CreateVehicleAsync(request);
             return Ok(new ApiResponse<int>(true, "Vehicle created", result.Data));
        }

        [HttpPut("{id}/price")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> UpdatePrice(int id, [FromBody] UpdatePriceRequest request)
        {
             var result = await _vehicleService.UpdatePriceAsync(id, request.Price);
             if (!result.IsSuccess) return NotFound(new ApiResponse<object>(false, result.ErrorMessage!));
             return Ok(new ApiResponse<bool>(true, "Price updated", true));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
             var result = await _vehicleService.DeleteVehicleAsync(id);
             if (!result.IsSuccess) return NotFound(new ApiResponse<object>(false, result.ErrorMessage!));
             return Ok(new ApiResponse<bool>(true, "Vehicle deleted", true));
        }

        [HttpGet("types")]
        public async Task<ActionResult<ApiResponse<List<VehicleTypeDto>>>> GetTypes()
        {
             var result = await _vehicleService.GetVehicleTypesAsync();
             return Ok(new ApiResponse<List<VehicleTypeDto>>(true, "Success", result.Data));
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PaginatedList<VehicleDto>>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
             var result = await _vehicleService.GetVehiclesAsync(page, pageSize);
             return Ok(new ApiResponse<PaginatedList<VehicleDto>>(true, "Success", result.Data));
        }
    }
}
