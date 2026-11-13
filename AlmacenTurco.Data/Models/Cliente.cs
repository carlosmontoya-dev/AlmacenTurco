using System;
using System.Collections.Generic;

namespace AlmacenTurco.Data.Models;

public partial class Cliente
{
    public string Identificacion { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
