using System.ComponentModel.DataAnnotations;

namespace DMGOTRAVEL.Domain.Entities;

public class Destino
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del destino es obligatorio")]
    [StringLength(150, ErrorMessage = "El nombre no puede exceder 150 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria")]
    [StringLength(1000, ErrorMessage = "La descripción no puede exceder 1000 caracteres")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ubicación es obligatoria")]
    [StringLength(200, ErrorMessage = "La ubicación no puede exceder 200 caracteres")]
    public string Ubicacion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El precio es obligatorio")]
    [Range(0.01, 999999.99, ErrorMessage = "El precio debe estar entre 0.01 y 999,999.99")]
    public decimal Precio { get; set; }

    public bool Disponibilidad { get; set; } = true;

    [StringLength(500, ErrorMessage = "La URL de la imagen no puede exceder 500 caracteres")]
    public string? ImagenUrl { get; set; }

    // Navegación
    public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
