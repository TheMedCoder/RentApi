using RentARideApplication.Common.Interfaces;
using RentARideDomain.Enums;
using Microsoft.EntityFrameworkCore;

namespace RentARideApi.Jobs
{
    public class RentalBackgroundJob
    {
        private readonly IApplicationDbContext _context;
        private readonly ILogger<RentalBackgroundJob> _logger;

        public RentalBackgroundJob(IApplicationDbContext context, ILogger<RentalBackgroundJob> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task CheckOverdueRentals()
        {
            var now = DateTime.UtcNow;
            
            var overdueRentals = await _context.Rentals
                .Where(r => r.Status == RentalStatus.Active && r.EndDate < now)
                .ToListAsync();

            foreach (var rental in overdueRentals)
            {
                 _logger.LogWarning("Rental {Id} is overdue. User {UserId} has not returned the car.", rental.Id, rental.UserId);
            }
        }
    }
}
