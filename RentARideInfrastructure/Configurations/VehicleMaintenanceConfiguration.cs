using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentARideDomain.Entities;

namespace RentARideInfrastructure.Configurations
{
    public class VehicleMaintenanceConfiguration : IEntityTypeConfiguration<VehicleMaintenance>
    {
        public void Configure(EntityTypeBuilder<VehicleMaintenance> builder)
        {
             builder.HasOne(vm => vm.Vehicle)
                  .WithOne(v => v.VehicleMaintenance)
                  .HasForeignKey<VehicleMaintenance>(vm => vm.VehicleId)
                  .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
