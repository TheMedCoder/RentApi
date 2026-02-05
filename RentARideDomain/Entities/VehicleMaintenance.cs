namespace RentARideDomain.Entities;

public class VehicleMaintenance
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime LastMaintenanceDate { get; set; }
    public DateTime NextMaintenanceDue { get; set; }

    // Foreign key: One-to-One with Vehicle (A vehicle has exactly one maintenance record)
    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
}
