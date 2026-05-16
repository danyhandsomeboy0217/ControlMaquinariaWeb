using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Maquina> Maquinas { get; set; }

        public DbSet<Mantenimiento> Mantenimientos { get; set; }
    }
}