using System;
using System.Collections.Generic;
using System.Text;

namespace AlmacenTurco.Desktop.DTO
{
    public class DetalleFacturaDTO
    {
        public string CodigoArticulo { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }
}
