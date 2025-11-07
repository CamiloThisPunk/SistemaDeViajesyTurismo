using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace DMGOTRAVEL.Web.DTOs;

public class PagoDTO
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El ID de la reserva es obligatorio")]
    [Display(Name = "Reserva")]
    public int ReservaId { get; set; }

    [Required(ErrorMessage = "El monto es obligatorio")]
    [Range(0.01, 999999.99, ErrorMessage = "El monto debe estar entre 0.01 y 999,999.99")]
    [Display(Name = "Monto")]
    [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = false)]
    public decimal Monto { get; set; }

    [Display(Name = "Fecha de Pago")]
    [DataType(DataType.Date)]
    public DateTime FechaPago { get; set; } = DateTime.Now;

    [Display(Name = "Estado del Pago")]
    public string EstadoPago { get; set; } = "Pendiente";

    [Display(Name = "Voucher")]
    public string? VoucherUrl { get; set; }

    [Display(Name = "Subir Voucher")]
    public IFormFile? VoucherFile { get; set; }

    // Propiedades adicionales para mostrar
    public string? NombreDestino { get; set; }
    public string? NombreUsuario { get; set; }
}
