using Microsoft.EntityFrameworkCore;
using PracticaFinal.Models;

namespace PracticaFinal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet <Clientes> clientes { get; set; }
        public DbSet <Servicio> servicios { get; set; }
        public DbSet <Categoria> categorias { get; set; }
        public DbSet <ServicioCategoria> servicioCategorias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ServicioCategoria>()
                .HasKey(sc => new { sc.servicioId, sc.categoriaId });

            modelBuilder.Entity<ServicioCategoria>()
                .HasOne(sc => sc.servicio)
                .WithMany(s => s.ServicioCategorias)
                .HasForeignKey(sc => sc.servicioId)
                .OnDelete(DeleteBehavior.Cascade);     // 

            modelBuilder.Entity<ServicioCategoria>()
                .HasOne(sc => sc.categoria)
                .WithMany(c => c.ServicioCategorias)
                .HasForeignKey(sc => sc.categoriaId)
                .OnDelete(DeleteBehavior.Cascade);     //
        }

    }
}
