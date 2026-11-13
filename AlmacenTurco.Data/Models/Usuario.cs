using System;
using System.Collections.Generic;

namespace AlmacenTurco.Data.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Usuario1 { get; set; } = null!;

    public string Clave { get; set; } = null!;

    public string Rol { get; set; } = null!;
}
