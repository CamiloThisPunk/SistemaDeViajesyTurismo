using System.ComponentModel.DataAnnotations;

namespace DMGOTRAVEL.Web.DTOs;

public class DestinoDTO
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del destino es obligatorio")]
    [StringLength(150, ErrorMessage = "El nombre no puede exceder 150 caracteres")]
    [Display(Name = "Nombre del Destino")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria")]
    [StringLength(1000, ErrorMessage = "La descripción no puede exceder 1000 caracteres")]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ubicación es obligatoria")]
    [StringLength(200, ErrorMessage = "La ubicación no puede exceder 200 caracteres")]
    [Display(Name = "Ubicación")]
    public string Ubicacion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El precio es obligatorio")]
    [Range(0.01, 999999.99, ErrorMessage = "El precio debe estar entre 0.01 y 999,999.99")]
    [Display(Name = "Precio")]
    [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = false)]
    public decimal Precio { get; set; }

    [Display(Name = "Disponible")]
    public bool Disponibilidad { get; set; } = true;

    [Display(Name = "Imagen")]
    public string? ImagenUrl { get; set; }
}
