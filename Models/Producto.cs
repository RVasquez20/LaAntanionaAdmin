using System;
using System.Collections.Generic;

namespace LaAntanonaAdmin.Models;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal PrecioNormal { get; set; }

    public decimal? PrecioOferta { get; set; }

    public bool? EsOfertaDelDia { get; set; }

    public bool? Destacado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public bool? Vendido { get; set; }

    public int CategoriaId { get; set; }

    public int? PromocionId { get; set; }

    public string Slug { get; set; } = null!;

    public string? Sku { get; set; }

    public virtual Categoria Categoria { get; set; } = null!;

    public virtual ICollection<ImagenesProducto> ImagenesProductos { get; set; } = new List<ImagenesProducto>();

    public virtual Promocione? Promocion { get; set; }
}
