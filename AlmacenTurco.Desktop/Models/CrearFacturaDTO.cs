using System;
using System.Collections.Generic;
using System.Text;

namespace AlmacenTurco.Desktop.DTO
{
    public class CrearFacturaDTO
    {
        public string IdentificacionCliente { get; set; } = string.Empty;
        public List<DetalleFacturaDTO> Detalles { get; set; } = new();
    }
}
