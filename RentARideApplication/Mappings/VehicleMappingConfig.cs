using Mapster;
using RentARideApplication.DTOs.Vehicle;
using RentARideDomain.Entities;

namespace RentARideApplication.Mappings
{
    public class VehicleMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Vehicle, VehicleDto>()
                .Map(dest => dest.VehicleType, src => src.VehicleType.Name)
                .Map(dest => dest.Status, src => src.Status.ToString());
        }
    }
}
