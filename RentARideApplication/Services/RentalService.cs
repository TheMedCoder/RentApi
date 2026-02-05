using Mapster;
using Microsoft.EntityFrameworkCore;
using RentARideApplication.Common.Interfaces;
using RentARideApplication.Common.Models;
using RentARideApplication.DTOs.Rental;
using RentARideDomain.Entities;
using RentARideDomain.Enums;

namespace RentARideApplication.Services
{
    public interface IRentalService
    {
        Task<ServiceResult<int>> BookRentalAsync(CreateRentalRequest request);
        Task<ServiceResult<PaginatedList<RentalDto>>> GetMyHistoryAsync(int pageNumber, int pageSize);
    }
    
    public class RentalService : IRentalService
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IPublicHolidayService _publicHolidayService;

        public RentalService(IApplicationDbContext context, ICurrentUserService currentUserService, IPublicHolidayService publicHolidayService)
        {
            _context = context;
            _currentUserService = currentUserService;
            _publicHolidayService = publicHolidayService;
        }

        public async Task<ServiceResult<int>> BookRentalAsync(CreateRentalRequest request)
        {
            // Check Overlap
            var overlap = await _context.Rentals
                .AnyAsync(r => r.VehicleId == request.VehicleId && 
                               r.Status != RentalStatus.Cancelled &&
                               r.StartDate < request.EndDate && r.EndDate > request.StartDate);
            
            if (overlap) return ServiceResult<int>.Failure("Vehicle is already rented during these dates.");

            var vehicle = await _context.Vehicles.FindAsync(request.VehicleId);
            if (vehicle == null) return ServiceResult<int>.Failure("Vehicle not found.", 404);

            // Calculate Price
            var days = (request.EndDate - request.StartDate).Days;
            if (days <= 0) days = 0; // Validation handles logic, but safety

            var basePrice = days * vehicle.DailyPrice;
            
            // Holidays
            var isHoliday = await _publicHolidayService.IsHolidayAsync(request.StartDate, "DE");
            if (isHoliday)
            {
                basePrice += basePrice * 0.10m;
            }

            // Amenities
            decimal amenitiesPrice = 0;
            var rentalAmenities = new List<RentalAmenity>();
            if (request.AmenityIds != null && request.AmenityIds.Any())
            {
                var amenities = await _context.Amenities.Where(a => request.AmenityIds.Contains(a.Id)).ToListAsync();
                foreach (var amenity in amenities)
                {
                    amenitiesPrice += amenity.Price;
                    rentalAmenities.Add(new RentalAmenity { AmenityId = amenity.Id });
                }
            }

            var totalPrice = basePrice + amenitiesPrice;

            if (int.TryParse(_currentUserService.UserId, out int userId))
            {
                 var rental = new Rental
                 {
                     VehicleId = request.VehicleId,
                     UserId = userId,
                     StartDate = request.StartDate,
                     EndDate = request.EndDate,
                     TotalPrice = totalPrice,
                     Status = RentalStatus.Pending,
                     RentalAmenities = rentalAmenities
                 };
     
                 _context.Rentals.Add(rental);
                 await _context.SaveChangesAsync(CancellationToken.None);
     
                 return ServiceResult<int>.Success(rental.Id);
            }
            return ServiceResult<int>.Failure("User ID invalid", 401);
        }

        public async Task<ServiceResult<PaginatedList<RentalDto>>> GetMyHistoryAsync(int pageNumber, int pageSize)
        {
            if (int.TryParse(_currentUserService.UserId, out int userId))
            {
                var query = _context.Rentals
                    .Where(r => r.UserId == userId)
                    .Include(r => r.Vehicle)
                    .ProjectToType<RentalDto>();

                var list = await PaginatedList<RentalDto>.CreateAsync(query, pageNumber, pageSize);
                return ServiceResult<PaginatedList<RentalDto>>.Success(list);
            }
            return ServiceResult<PaginatedList<RentalDto>>.Failure("User ID invalid", 401);
        }
    }
}
