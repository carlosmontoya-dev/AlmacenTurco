
using System.ComponentModel.DataAnnotations;

namespace AlmacenTurco.API.DTOs
{
    public class CrearFacturaDTO
    {
        [Required]
        public string IdentificacionCliente { get; set; } = string.Empty;

        [Required]
        [MinLength(1, ErrorMessage = "La factura debe tener al menos un artículo.")]
        public List<DetalleFacturaDTO> Detalles { get; set; } = new();
    }
}

