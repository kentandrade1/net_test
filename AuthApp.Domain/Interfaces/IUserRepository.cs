using AuthApp.Domain.Entities;

namespace AuthApp.Domain.Interfaces
{

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(Guid id);
    Task AddUser(User user);

    Task<bool> GetEmailExist(string email);

    Task SaveChange();
} 

} 
