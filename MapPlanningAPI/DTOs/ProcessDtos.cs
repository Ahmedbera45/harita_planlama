namespace MapPlanningAPI.DTOs
{
    public class CalculateFeeDto
    {
        public string ProcessType { get; set; } = string.Empty; // "TEVHID", "IFRAZ"
        public decimal Area { get; set; }
    }

    public class CreateProcessDto
    {
        public int UserId { get; set; }
        public string ProcessType { get; set; } = string.Empty;
        public int Ada { get; set; }
        public int Parsel { get; set; }
        public decimal Area { get; set; }
    }

    public record LoginDto(string Username, string Password);
    public record RegisterDto(string Username, string Password, string Role);
    public record TokenResponseDto(string Token, DateTime Expiration);
}
