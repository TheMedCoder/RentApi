using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentARideDomain.Entities;

namespace RentARideInfrastructure.Configurations
{
    public class RentalConfiguration : IEntityTypeConfiguration<Rental>
    {
        public void Configure(EntityTypeBuilder<Rental> builder)
        {
             builder.HasOne(r => r.User)
                  .WithMany(u => u.Rentals)
                  .HasForeignKey(r => r.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Vehicle)
                  .WithMany(v => v.Rentals)
                  .HasForeignKey(r => r.VehicleId)
                  .OnDelete(DeleteBehavior.Restrict);

            builder.Property(r => r.TotalPrice)
                  .HasPrecision(18, 2);
        }
    }
}
