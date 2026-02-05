using System.ComponentModel.DataAnnotations;

namespace RentARideApplication.DTOs.Vehicle
{
    public record UpdatePriceRequest([Required] decimal Price);
}
