using DMGOTRAVEL.Domain.Entities;
using DMGOTRAVEL.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DMGOTRAVEL.Infrastructure.Seeders;

public static class DataSeeder
{
    public static async Task SeedAsync(DMGOTRAVELDbContext context)
    {
        // Asegurar que la base de datos esté creada
        await context.Database.MigrateAsync();

        // Seed Administrador
        if (!await context.Administrador.AnyAsync())
        {
            var admin = new Administrador
            {
                Nombre = "Administrador Principal",
                Email = "admin@dmgotravel.com",
                Contraseña = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Rol = "Administrador"
            };
            await context.Administrador.AddAsync(admin);
            await context.SaveChangesAsync();
        }

        // Seed Destinos
        if (!await context.Destino.AnyAsync())
        {
            var destinos = new List<Destino>
            {
                new Destino
                {
                    Nombre = "Machu Picchu",
                    Descripcion = "Una de las siete maravillas del mundo moderno, ubicada en Cusco, Perú. Incluye guía turístico, transporte y entrada.",
                    Ubicacion = "Cusco, Perú",
                    Precio = 450.00m,
                    Disponibilidad = true,
                    ImagenUrl = "/images/destinos/machu-picchu.jpg"
                },
                new Destino
                {
                    Nombre = "Islas Galápagos",
                    Descripcion = "Explora la increíble biodiversidad de las Islas Galápagos en Ecuador. Tour de 5 días con alojamiento incluido.",
                    Ubicacion = "Ecuador",
                    Precio = 1200.00m,
                    Disponibilidad = true,
                    ImagenUrl = "/images/destinos/galapagos.jpg"
                },
                new Destino
                {
                    Nombre = "Cartagena de Indias",
                    Descripcion = "Ciudad colonial con hermosas playas y murallas históricas. Paquete de 3 días con hotel 4 estrellas.",
                    Ubicacion = "Cartagena, Colombia",
                    Precio = 350.00m,
                    Disponibilidad = true,
                    ImagenUrl = "/images/destinos/cartagena.jpg"
                },
                new Destino
                {
                    Nombre = "Patagonia Argentina",
                    Descripcion = "Aventura inolvidable en los glaciares de la Patagonia. Incluye trekking, alojamiento y comidas.",
                    Ubicacion = "El Calafate, Argentina",
                    Precio = 890.00m,
                    Disponibilidad = true,
                    ImagenUrl = "/images/destinos/patagonia.jpg"
                },
                new Destino
                {
                    Nombre = "Cancún",
                    Descripcion = "Playas paradisíacas del Caribe Mexicano. Resort todo incluido por 7 días.",
                    Ubicacion = "Cancún, México",
                    Precio = 680.00m,
                    Disponibilidad = true,
                    ImagenUrl = "/images/destinos/cancun.jpg"
                },
                new Destino
                {
                    Nombre = "Salar de Uyuni",
                    Descripcion = "El desierto de sal más grande del mundo. Tour de 3 días con alojamiento en hotel de sal.",
                    Ubicacion = "Uyuni, Bolivia",
                    Precio = 320.00m,
                    Disponibilidad = true,
                    ImagenUrl = "/images/destinos/salar-uyuni.jpg"
                }
            };

            await context.Destino.AddRangeAsync(destinos);
            await context.SaveChangesAsync();
        }

        // Seed Usuario de prueba
        if (!await context.Usuario.AnyAsync())
        {
            var usuario = new Usuario
            {
                NombreCompleto = "Juan Pérez",
                Email = "juan.perez@example.com",
                Contraseña = BCrypt.Net.BCrypt.HashPassword("Usuario123!"),
                Telefono = "+51 987654321",
                Direccion = "Av. Principal 123, Lima, Perú",
                FechaRegistro = DateTime.Now,
                Rol = "Usuario"
            };
            await context.Usuario.AddAsync(usuario);
            await context.SaveChangesAsync();
        }
    }
}
