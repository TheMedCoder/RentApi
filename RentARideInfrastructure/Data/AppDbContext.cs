using Microsoft.EntityFrameworkCore;
using RentARideDomain.Entities;

namespace RentARideInfrastructure.Data;

using RentARideApplication.Common.Interfaces;

public class AppDbContext : DbContext, IApplicationDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehicleType> VehicleTypes => Set<VehicleType>();
    public DbSet<VehicleMaintenance> VehicleMaintenances => Set<VehicleMaintenance>();
    public DbSet<Rental> Rentals => Set<Rental>();
    public DbSet<Amenity> Amenities => Set<Amenity>();
    public DbSet<RentalAmenity> RentalAmenities => Set<RentalAmenity>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
