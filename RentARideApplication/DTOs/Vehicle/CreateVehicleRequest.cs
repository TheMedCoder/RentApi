using System.ComponentModel.DataAnnotations;
using RentARideDomain.Enums;

namespace RentARideApplication.DTOs.Vehicle
{
    public record CreateVehicleRequest(
        [Required] string Model, 
        int Year, 
        [Required] string LicensePlate, 
        decimal DailyPrice, 
        int VehicleTypeId, 
        VehicleStatus Status);
}
