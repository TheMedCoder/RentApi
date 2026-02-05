using RentARideDomain.Enums;
using RentARideDomain.Common;

namespace RentARideDomain.Entities;

public class User : IAuditable
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty; // Unique index constraint
    public string PasswordHash { get; set; } = string.Empty;
    public Roles Roles { get; set; }

    // Navigation property: One-to-Many with Rental
    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
    public DateTime CreatedOnUtc { get; set; }
    public DateTime? ModifiedOnUtc { get; set; }
}
