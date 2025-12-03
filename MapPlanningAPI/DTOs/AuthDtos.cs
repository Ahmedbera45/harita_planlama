namespace MapPlanningAPI.DTOs
{
    public record LoginDto(string Username, string Password);
    public record RegisterDto(string Username, string Password, string Role);
    public record TokenResponseDto(string Token, DateTime Expiration);
}
