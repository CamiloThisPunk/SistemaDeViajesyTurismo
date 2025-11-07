using System.ComponentModel.DataAnnotations;

namespace DMGOTRAVEL.Web.DTOs;

public class ReservaDTO
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un usuario")]
    [Display(Name = "Usuario")]
    public int UsuarioId { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un destino")]
    [Display(Name = "Destino")]
    public int DestinoId { get; set; }

    [Required(ErrorMessage = "La fecha de reserva es obligatoria")]
    [Display(Name = "Fecha de Reserva")]
    [DataType(DataType.Date)]
    public DateTime FechaReserva { get; set; }

    [Required(ErrorMessage = "El número de personas es obligatorio")]
    [Range(1, 50, ErrorMessage = "El número de personas debe estar entre 1 y 50")]
    [Display(Name = "Número de Personas")]
    public int NumeroPersonas { get; set; }

    [Display(Name = "Estado")]
    public string Estado { get; set; } = "Pendiente";

    [Display(Name = "Fecha de Creación")]
    public DateTime FechaCreacion { get; set; }

    // Propiedades de navegación para mostrar
    public string? NombreUsuario { get; set; }
    public string? NombreDestino { get; set; }
    public decimal? PrecioTotal { get; set; }
}
