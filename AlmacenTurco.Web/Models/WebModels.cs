namespace AlmacenTurco.Web.Models
{
    public class LoginRequest
    {
        public string Usuario { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public string Mensaje { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }

    public class ArticuloModel
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }

    public class FacturaResumenModel
    {
        public int IdFactura { get; set; }
        public DateTime Fecha { get; set; }
        public string IdentificacionCliente { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }

    public class DetalleFacturaItemModel
    {
        public string CodigoArticulo { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class FacturaDetalleCompletoModel
    {
        public FacturaResumenModel Factura { get; set; } = new();
        public List<DetalleFacturaItemModel> Detalles { get; set; } = new();
    }
}
