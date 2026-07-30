using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ReservasFondoXYZ.Data.Entities;
using ReservasFondoXYZ.Data.StoredProcedures;


namespace ReservasFondoXYZ.Data
{
    public partial class ReservasContext : IdentityDbContext<ApplicationUser>
    {
        public ReservasContext(DbContextOptions<ReservasContext> options)
            : base(options)
        {
        }

        // DbSets de negocio (Tablas de la base de datos)
        public virtual DbSet<Alojamiento> Alojamientos { get; set; }
        public virtual DbSet<Ocupacion> Ocupacion { get; set; }
        public virtual DbSet<Reserva> Reservas { get; set; }
        public virtual DbSet<ReservaDetalle> ReservaDetalles { get; set; }
        public virtual DbSet<Sede> Sedes { get; set; }
        public virtual DbSet<Tarifa> Tarifas { get; set; }
        public virtual DbSet<Temporada> Temporadas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configura Identity
            base.OnModelCreating(modelBuilder);

            // mapeo de los store procedures a entidades sin clave (keyless entities)
            modelBuilder.Entity<DisponibilidadResult>(eb => { eb.HasNoKey(); });
            modelBuilder.Entity<TarifaResult>(eb => { eb.HasNoKey(); });
            modelBuilder.Entity<CalcularTotalResult>(eb => { eb.HasNoKey(); });
            modelBuilder.Entity<VerificarDisponibilidadResult>(eb => { eb.HasNoKey(); });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}