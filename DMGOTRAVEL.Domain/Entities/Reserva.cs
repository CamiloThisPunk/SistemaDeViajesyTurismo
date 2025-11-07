using System.ComponentModel.DataAnnotations;

namespace DMGOTRAVEL.Domain.Entities;

public class Reserva
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El ID del usuario es obligatorio")]
    public int UsuarioId { get; set; }

    [Required(ErrorMessage = "El ID del destino es obligatorio")]
    public int DestinoId { get; set; }

    [Required(ErrorMessage = "La fecha de reserva es obligatoria")]
    public DateTime FechaReserva { get; set; }

    [Required(ErrorMessage = "El número de personas es obligatorio")]
    [Range(1, 50, ErrorMessage = "El número de personas debe estar entre 1 y 50")]
    public int NumeroPersonas { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio")]
    [StringLength(50, ErrorMessage = "El estado no puede exceder 50 caracteres")]
    public string Estado { get; set; } = "Pendiente"; // Pendiente, Confirmada, Cancelada

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    // Navegación
    public Usuario Usuario { get; set; } = null!;
    public Destino Destino { get; set; } = null!;
    public Pago? Pago { get; set; }
}
