
namespace AuthApp.Domain.Entities   // como el "módulo" — indica dónde vive este archivo
{
    public class User               // public = accesible desde otros proyectos
    {
        public Guid Id { get; set; }         // propiedad con getter y setter
        public string Username { get; set; } = string.Empty;  
        public string Email { get; set; } = string.Empty;  
        public string PasswordHash { get; set; } = string.Empty;  

        public int RoleId { get; set; }

        public Role Role { get; set; } = null!;
        public static User Create(
            string username, string email, string passwordHash, int roleId)
        {
            return new User
            {
            Id = Guid.NewGuid(),
            Username = username,
            Email = email,
            PasswordHash = passwordHash,
            RoleId = roleId
            };
        }
        public bool VerifyPassword(string password)
            {
                return BCrypt.Net.BCrypt.Verify(password, PasswordHash);
            }
    }

    
}