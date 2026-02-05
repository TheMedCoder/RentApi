using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentARideDomain.Entities;

namespace RentARideInfrastructure.Configurations
{
    public class VehicleTypeConfiguration : IEntityTypeConfiguration<VehicleType>
    {
        public void Configure(EntityTypeBuilder<VehicleType> builder)
        {
            builder.HasKey(t => t.Id);
            
            builder.Property(t => t.Name)
                .HasMaxLength(50)
                .IsRequired();
            
            builder.Property(t => t.Description)
                .HasMaxLength(200);

            builder.HasData(
                new VehicleType { Id = 1, Name = "Economy", Description = "Fuel-efficient and affordable." },
                new VehicleType { Id = 2, Name = "Sedan", Description = "Comfortable for 4-5 passengers." },
                new VehicleType { Id = 3, Name = "SUV", Description = "Spacious and good for off-road." },
                new VehicleType { Id = 4, Name = "Luxury", Description = "Premium experience." },
                new VehicleType { Id = 5, Name = "Van", Description = "Good for large groups." }
            );
        }
    }
}
