using System;
using System.Collections.Generic;

namespace LaAntanonaAdmin.Models;

public partial class Promocione
{
    public int IdPromocion { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public string? BannerUrl { get; set; }

    public bool? Activa { get; set; }

    public string? LayoutType { get; set; }

    public string? Slug { get; set; }

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
