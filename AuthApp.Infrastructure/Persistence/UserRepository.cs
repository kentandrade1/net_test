

using AuthApp.Domain.Entities;
using AuthApp.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuthApp.Infrastructure.Persistence
{
    
    public class UserRepository : IUserRepository
    {
         private readonly AppDbContext _context;

        // 2. Constructor - ADENTRO de la clase
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public async  Task AddUser(User user)
        {
             await _context.Users.AddAsync(user);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> GetEmailExist(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
            
        }

        public async Task SaveChange()
        {
           await _context.SaveChangesAsync();
        }
    }
}