namespace RentARideApplication.DTOs.Vehicle
{
    public record VehicleDto(int Id, string Model, int Year, string LicensePlate, decimal DailyPrice, string VehicleType, string Status);
}
