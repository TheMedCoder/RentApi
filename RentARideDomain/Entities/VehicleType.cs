namespace RentARideDomain.Entities;

public class VehicleType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // e.g., "SUV", "Economy", "Salon"
    public string Description { get; set; } = string.Empty;

    // Navigation property: One-to-Many with Vehicle
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
