namespace MapPlanningAPI.DTOs
{
    public record CalculateFeeDto(string ProcessType, decimal Area);

    public record CreateProcessDto(
        string ProcessType,
        int Ada,
        int Parsel,
        decimal Area,
        int UserId // Optional: could be inferred from token but kept for simplicity/flexibility as per request
    );
}
