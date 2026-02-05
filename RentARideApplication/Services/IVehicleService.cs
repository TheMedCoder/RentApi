using RentARideApplication.Common.Models;
using RentARideApplication.DTOs.Vehicle;

namespace RentARideApplication.Services
{
    public interface IVehicleService
    {
        Task<ServiceResult<int>> CreateVehicleAsync(CreateVehicleRequest request);
        Task<ServiceResult<bool>> UpdatePriceAsync(int id, decimal newPrice);
        Task<ServiceResult<bool>> DeleteVehicleAsync(int id);
        Task<ServiceResult<List<VehicleTypeDto>>> GetVehicleTypesAsync();
        Task<ServiceResult<PaginatedList<VehicleDto>>> GetVehiclesAsync(int pageNumber, int pageSize);
    }
}
