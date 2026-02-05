namespace RentARideDomain.Entities;

/// <summary>
/// Join entity for Many-to-Many relationship between Rental and Amenity
/// </summary>
public class RentalAmenity
{
    public int RentalId { get; set; }
    public Rental Rental { get; set; } = null!;

    public int AmenityId { get; set; }
    public Amenity Amenity { get; set; } = null!;
}
