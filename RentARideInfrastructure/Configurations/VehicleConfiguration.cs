using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentARideDomain.Entities;

namespace RentARideInfrastructure.Configurations
{
    public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
    {
        public void Configure(EntityTypeBuilder<Vehicle> builder)
        {
            builder.HasOne(v => v.VehicleType)
                  .WithMany(vt => vt.Vehicles)
                  .HasForeignKey(v => v.VehicleTypeId)
                  .OnDelete(DeleteBehavior.Restrict);

            builder.Property(v => v.DailyPrice)
                  .HasPrecision(18, 2);

            builder.HasQueryFilter(v => !v.IsDeleted);
        }
    }
}
