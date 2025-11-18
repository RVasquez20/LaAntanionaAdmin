using System;
using System.Collections.Generic;

namespace LaAntanonaAdmin.Models;

public partial class ImagenesProducto
{
    public int IdImagenProducto { get; set; }

    public string NombreArchivo { get; set; } = null!;

    public bool? EsPrincipal { get; set; }

    public int IdProducto { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
