namespace RentARideApplication.DTOs.Rental
{
    public record RentalDto(int Id, DateTime StartDate, DateTime EndDate, decimal TotalPrice, string Status, string VehicleModel);
}
