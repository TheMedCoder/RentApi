using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using FluentValidation;
using Mapster;
using MapsterMapper;
using RentARideApplication.Services;

namespace RentARideApplication
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
             services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
             
             var config = TypeAdapterConfig.GlobalSettings;
             config.Scan(Assembly.GetExecutingAssembly());
             
             services.AddSingleton(config);
             services.AddScoped<IMapper, ServiceMapper>();
             
             // Services
             services.AddScoped<IAuthService, AuthService>();
             services.AddScoped<IVehicleService, VehicleService>();
             services.AddScoped<IRentalService, RentalService>();

             return services;
        }
    }
}
