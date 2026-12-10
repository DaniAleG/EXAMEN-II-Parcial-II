using System;
using System.Collections.Generic;

namespace MoldeMVC_Core.Models;

public partial class Pedido
{
    public int PedidoId { get; set; }

    public int? ClienteId { get; set; }

    public DateTime? FechaPedido { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual ICollection<PedidosItem> PedidosItems { get; set; } = new List<PedidosItem>();
}
