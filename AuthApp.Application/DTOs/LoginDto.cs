namespace AuthApp.Application.DTOs
{
    public record LoginUserDto(
        string Email,
        string Password
    );
}