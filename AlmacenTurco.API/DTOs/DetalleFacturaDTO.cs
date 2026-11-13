
using System.ComponentModel.DataAnnotations;

namespace AlmacenTurco.API.DTOs
{
    public class DetalleFacturaDTO
    {
        [Required]
        public string CodigoArticulo { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public int Cantidad { get; set; }
    }
}
