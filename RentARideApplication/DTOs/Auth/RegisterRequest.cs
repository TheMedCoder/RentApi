using System.ComponentModel.DataAnnotations;

namespace RentARideApplication.DTOs.Auth
{
    public record RegisterRequest(
        [Required] string FirstName, 
        [Required] string LastName, 
        [Required, EmailAddress] string Email, 
        [Required] string Password);
}
