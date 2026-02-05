using RentARideDomain.Enums;
using RentARideDomain.Common;

namespace RentARideDomain.Entities;

public class Rental : IAuditable
{
    public int Id { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalPrice { get; set; }
    public RentalStatus Status { get; set; }

    // Foreign key: Many-to-One with User
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // Foreign key: Many-to-One with Vehicle
    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    // Navigation property: Many-to-Many with Amenity through RentalAmenity
    public ICollection<RentalAmenity> RentalAmenities { get; set; } = new List<RentalAmenity>();
    public DateTime CreatedOnUtc { get; set; }
    public DateTime? ModifiedOnUtc { get; set; }
}
