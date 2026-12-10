using System;
using System.Collections.Generic;

namespace MoldeMVC_Core.Models;

public partial class Producto
{
    public int ProductoId { get; set; }

    public string NombreProducto { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public decimal Precio { get; set; }

    public string Imagen { get; set; } = null!;

    public int Stock { get; set; }

    public int CodigoProveedor { get; set; }

    public virtual Proveedor CodigoProveedorNavigation { get; set; } = null!;

    public virtual ICollection<PedidosItem> PedidosItems { get; set; } = new List<PedidosItem>();
}
