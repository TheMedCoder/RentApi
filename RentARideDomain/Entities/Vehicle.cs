using RentARideDomain.Enums;
using RentARideDomain.Common;

namespace RentARideDomain.Entities;

public class Vehicle : IAuditable, ISoftDeletable
{
    public int Id { get; set; }
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public decimal DailyPrice { get; set; }
    public VehicleStatus Status { get; set; }

    // Foreign key: Many-to-One with VehicleType
    public int VehicleTypeId { get; set; }
    public VehicleType VehicleType { get; set; } = null!;

    // Navigation property: One-to-Many with Rental
    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();

    // Navigation property: One-to-One with VehicleMaintenance
    public VehicleMaintenance? VehicleMaintenance { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedOnUtc { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime? ModifiedOnUtc { get; set; }
}
