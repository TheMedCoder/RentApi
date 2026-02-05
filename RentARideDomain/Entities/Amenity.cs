namespace RentARideDomain.Entities;

public class Amenity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // e.g., "GPS", "Child Seat"
    public decimal Price { get; set; }

    // Navigation property: Many-to-Many with Rental through RentalAmenity
    public ICollection<RentalAmenity> RentalAmenities { get; set; } = new List<RentalAmenity>();
}
