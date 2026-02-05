using System.ComponentModel.DataAnnotations;

namespace RentARideApplication.DTOs.Auth
{
    public record LoginRequest(
        [Required, EmailAddress] string Email, 
        [Required] string Password);
}
