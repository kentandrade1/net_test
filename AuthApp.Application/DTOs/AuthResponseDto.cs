namespace AuthApp.Application.DTOs
{
    public record AuthResponseDto(
        string Token,
        string Username,
        string Role,
        DateTime ExpiresAt
    );
}