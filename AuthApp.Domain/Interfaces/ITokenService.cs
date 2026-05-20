using AuthApp.Domain.Entities;

namespace AuthApp.Domain.Interfaces
{

public interface ITokenService
{
    string GenerateToken(User user);
}  
} 
