using Microsoft.EntityFrameworkCore;
using ApiNudoStudio;
using ApiNudoStudio.Models;

namespace ApiNudoStudio.Data
{
    public class NudoStudioContext : DbContext
    {
        public NudoStudioContext(DbContextOptions<NudoStudioContext> options)
            : base(options) { }

        public DbSet<Producto>Productos { get; set; }
        public DbSet<Usuario>Usuarios { get; set; }
    }
}
