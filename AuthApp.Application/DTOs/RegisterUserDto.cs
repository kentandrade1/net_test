namespace AuthApp.Application.DTOs
{
    public record RegisterUserDto(
        string Username,
        string Email,
        string Password,
        int RoleId
    );
}