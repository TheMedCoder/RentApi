using System.ComponentModel.DataAnnotations;

namespace RentARideApplication.DTOs.Rental
{
    public record CreateRentalRequest(
        [Required] int VehicleId, 
        [Required] DateTime StartDate, 
        [Required] DateTime EndDate, 
        List<int>? AmenityIds);
}
