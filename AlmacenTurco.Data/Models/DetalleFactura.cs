using System;
using System.Collections.Generic;

namespace AlmacenTurco.Data.Models;

public partial class DetalleFactura
{
    public int IdDetalle { get; set; }

    public int? IdFactura { get; set; }

    public string? CodigoArticulo { get; set; }

    public int Cantidad { get; set; }

    public decimal Subtotal { get; set; }

    public virtual Articulo? CodigoArticuloNavigation { get; set; }

    public virtual Factura? IdFacturaNavigation { get; set; }
}
