using DMGOTRAVEL.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DMGOTRAVEL.Infrastructure.Data;

public class DMGOTRAVELDbContext : IdentityDbContext<IdentityUser>
{
    public DMGOTRAVELDbContext(DbContextOptions<DMGOTRAVELDbContext> options) : base(options)
    {
    }

    public DbSet<Administrador> Administrador { get; set; }
    public DbSet<Usuario> Usuario { get; set; }
    public DbSet<Destino> Destino { get; set; }
    public DbSet<Reserva> Reserva { get; set; }
    public DbSet<Pago> Pago { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de Administrador
        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.ToTable("Administrador");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Contraseña).IsRequired();
            entity.Property(e => e.Rol).HasMaxLength(50).HasDefaultValue("Administrador");
        });

        // Configuración de Usuario
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuario");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.NombreCompleto).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Contraseña).IsRequired();
            entity.Property(e => e.Telefono).HasMaxLength(20);
            entity.Property(e => e.Direccion).HasMaxLength(250);
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("GETDATE()");
            entity.Property(e => e.Rol).HasMaxLength(50).HasDefaultValue("Usuario");
        });

        // Configuración de Destino
        modelBuilder.Entity<Destino>(entity =>
        {
            entity.ToTable("Destino");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Descripcion).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.Ubicacion).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Precio).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.Disponibilidad).HasDefaultValue(true);
            entity.Property(e => e.ImagenUrl).HasMaxLength(500);
        });

        // Configuración de Reserva
        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.ToTable("Reserva");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FechaReserva).IsRequired();
            entity.Property(e => e.NumeroPersonas).IsRequired();
            entity.Property(e => e.Estado).IsRequired().HasMaxLength(50).HasDefaultValue("Pendiente");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("GETDATE()");

            // Relación con Usuario
            entity.HasOne(e => e.Usuario)
                .WithMany(u => u.Reservas)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación con Destino
            entity.HasOne(e => e.Destino)
                .WithMany(d => d.Reservas)
                .HasForeignKey(e => e.DestinoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de Pago
        modelBuilder.Entity<Pago>(entity =>
        {
            entity.ToTable("Pago");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Monto).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.FechaPago).IsRequired();
            entity.Property(e => e.EstadoPago).IsRequired().HasMaxLength(50).HasDefaultValue("Pendiente");
            entity.Property(e => e.VoucherUrl).HasMaxLength(500);

            // Relación con Reserva (1:1)
            entity.HasOne(e => e.Reserva)
                .WithOne(r => r.Pago)
                .HasForeignKey<Pago>(e => e.ReservaId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
