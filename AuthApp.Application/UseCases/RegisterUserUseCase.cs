using AuthApp.Application.DTOs;
using AuthApp.Domain.Entities;
using AuthApp.Domain.Interfaces;
namespace AuthApp.Application.UseCases
{

public class RegisterUserUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    // Constructor — recibe las interfaces (inyección de dependencias)
    public RegisterUserUseCase(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> ExecuteAsync(RegisterUserDto dto)
    {
        bool exists = await _userRepository.GetEmailExist(dto.Email);
        if (exists)
        {
          throw new InvalidOperationException("Ya existe este Email");   
        }
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        User user = User.Create(dto.Username, dto.Email, passwordHash, dto.RoleId);
        await _userRepository.AddUser(user);
        await _userRepository.SaveChange();
        var savedUser = await _userRepository.GetByEmailAsync(dto.Email);
        string token = _tokenService.GenerateToken(savedUser!);

        return new AuthResponseDto(token, savedUser!.Username, savedUser.Role.Name, DateTime.UtcNow.AddHours(8));
    }
}
}
