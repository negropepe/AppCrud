using Microsoft.EntityFrameworkCore;
using AppCrud.Models;

namespace AppCrud.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
            
        }
        public DbSet<Empleado> Empleados { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Empleado>(tb => { 
                tb.HasKey(col => col.IdEmpleado);
                tb.Property(col => col.IdEmpleado)
                .ValueGeneratedOnAdd()
                .UseIdentityColumn();

                tb.Property(col => col.NombreCompleto).IsRequired().HasMaxLength(50);
                tb.Property(e => e.Correo).IsRequired().HasMaxLength(100);
                tb.Property(e => e.FechaContrato).IsRequired();
                tb.Property(e => e.Activo).IsRequired();
            });
            modelBuilder.Entity<Empleado>().ToTable("Empleado");
        }
    }
}
