using AuthApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthApp.Infrastructure.Persistence
{
    public class AppDbContext : DbContext   // hereda de DbContext (como extends en JS)
    {
        // Constructor — recibe la configuración de conexión
        // el ": base(options)" le pasa esa config al padre DbContext
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Estas son tus "tablas" — equivale a sequelize.define(...)
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();

        // Aquí configuras relaciones y datos iniciales (seeders)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed de roles — como tus seeders/ en Node
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "User" },
                new Role { Id = 3, Name = "Manager" }
            );

            // Relación User → Role (como belongsTo en Sequelize)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany()
                .HasForeignKey(u => u.RoleId);
        }
    }
}