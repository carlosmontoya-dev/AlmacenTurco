using System;
using System.Collections.Generic;

namespace AlmacenTurco.Data.Models;

public partial class Factura
{
    public int IdFactura { get; set; }

    public DateTime? Fecha { get; set; }

    public string? IdentificacionCliente { get; set; }

    public decimal Total { get; set; }

    public virtual ICollection<DetalleFactura> DetalleFacturas { get; set; } = new List<DetalleFactura>();

    public virtual Cliente? IdentificacionClienteNavigation { get; set; }
}
