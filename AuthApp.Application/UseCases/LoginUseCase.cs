using AuthApp.Application.DTOs;
using AuthApp.Domain.Entities;
using AuthApp.Domain.Interfaces;
namespace AuthApp.Application.UseCases
{

public class LoginUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    // Constructor — recibe las interfaces (inyección de dependencias)
    public LoginUseCase(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> ExecuteAsync(LoginUserDto dto)
    {
        User? user = await _userRepository.GetByEmailAsync(dto.Email);
        if (user == null)
        {
          throw new UnauthorizedAccessException("Credenciales inválidas.");   
        }
        if (!user.VerifyPassword(dto.Password))
        throw new UnauthorizedAccessException("Credenciales inválidas.");

        string token = _tokenService.GenerateToken(user);

        return new AuthResponseDto(token, user.Username, user.Role.Name, DateTime.UtcNow.AddHours(8));
    }
}
}
