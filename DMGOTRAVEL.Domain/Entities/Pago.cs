using System.ComponentModel.DataAnnotations;

namespace DMGOTRAVEL.Domain.Entities;

public class Pago
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El ID de la reserva es obligatorio")]
    public int ReservaId { get; set; }

    [Required(ErrorMessage = "El monto es obligatorio")]
    [Range(0.01, 999999.99, ErrorMessage = "El monto debe estar entre 0.01 y 999,999.99")]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "La fecha de pago es obligatoria")]
    public DateTime FechaPago { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "El estado del pago es obligatorio")]
    [StringLength(50, ErrorMessage = "El estado no puede exceder 50 caracteres")]
    public string EstadoPago { get; set; } = "Pendiente"; // Pendiente, Aprobado, Rechazado

    [StringLength(500, ErrorMessage = "La URL del voucher no puede exceder 500 caracteres")]
    public string? VoucherUrl { get; set; }

    // Navegación
    public Reserva Reserva { get; set; } = null!;
}
