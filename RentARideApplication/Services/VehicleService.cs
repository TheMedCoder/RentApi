using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using RentARideApplication.Common.Interfaces;
using RentARideApplication.Common.Models;
using RentARideApplication.DTOs.Vehicle;
using RentARideDomain.Entities;

namespace RentARideApplication.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private const string VehicleTypesCacheKey = "vehicle_types";

        public VehicleService(IApplicationDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<ServiceResult<int>> CreateVehicleAsync(CreateVehicleRequest request)
        {
            var vehicle = request.Adapt<Vehicle>();
            // Ensure ID is 0
            vehicle.Id = 0;
            
            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync(CancellationToken.None);
            
            // Invalidate cache if we added a type? No, we added a vehicle.
            // If request had new type? No, VehicleTypeId is passed.
            
            return ServiceResult<int>.Success(vehicle.Id);
        }

        public async Task<ServiceResult<bool>> UpdatePriceAsync(int id, decimal newPrice)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null) return ServiceResult<bool>.Failure("Vehicle not found", 404);

            vehicle.DailyPrice = newPrice;
            await _context.SaveChangesAsync(CancellationToken.None);
            return ServiceResult<bool>.Success(true);
        }

        public async Task<ServiceResult<bool>> DeleteVehicleAsync(int id)
        {
             var vehicle = await _context.Vehicles.FindAsync(id);
             if (vehicle == null) return ServiceResult<bool>.Failure("Vehicle not found", 404);

             _context.Vehicles.Remove(vehicle);
             await _context.SaveChangesAsync(CancellationToken.None);
             return ServiceResult<bool>.Success(true);
        }

        public async Task<ServiceResult<List<VehicleTypeDto>>> GetVehicleTypesAsync()
        {
            if (!_cache.TryGetValue(VehicleTypesCacheKey, out List<VehicleTypeDto>? types))
            {
                types = await _context.VehicleTypes
                    .ProjectToType<VehicleTypeDto>()
                    .ToListAsync();

                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromHours(1));

                _cache.Set(VehicleTypesCacheKey, types, cacheEntryOptions);
            }
            return ServiceResult<List<VehicleTypeDto>>.Success(types!);
        }

        public async Task<ServiceResult<PaginatedList<VehicleDto>>> GetVehiclesAsync(int pageNumber, int pageSize)
        {
            var query = _context.Vehicles
                .ProjectToType<VehicleDto>();

            var list = await PaginatedList<VehicleDto>.CreateAsync(query, pageNumber, pageSize);
            return ServiceResult<PaginatedList<VehicleDto>>.Success(list);
        }
    }
}
