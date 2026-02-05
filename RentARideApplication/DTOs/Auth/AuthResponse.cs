namespace RentARideApplication.DTOs.Auth
{
    public record AuthResponse(int Id, string Email, string Token, string Roles);
}
