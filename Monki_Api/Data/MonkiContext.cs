using Microsoft.EntityFrameworkCore;
using Monki_Api.Models;

namespace Monki_Api.Data
{
    public class MonkiContext : DbContext
    {
        public MonkiContext(DbContextOptions<MonkiContext> options) : base(options)
        {
        }
        public DbSet<UsuarioModel> Usuarios { get; set; }
        public DbSet<MazoModel> Mazos { get; set; }

        public DbSet<TarjetaModel> Tarjetas { get; set; }
    }
}
