using System;
using System.Collections.Generic;

namespace MoldeMVC_Core.Models;

public partial class PedidosItem
{
    public int PedidoItemId { get; set; }

    public int PedidoId { get; set; }

    public int ProductoId { get; set; }

    public int Cantidad { get; set; }

    public virtual Pedido Pedido { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;
}
