namespace BlogApi.DTOs
{
    public record LoginRequest(string Email, string Password);
    public record RegisterRequest(string Username, string Email, string Password);
    public record AuthResultDto(string Token, string Username, string Email);
}
