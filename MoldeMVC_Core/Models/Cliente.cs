using System;
using System.Collections.Generic;

namespace MoldeMVC_Core.Models;

public partial class Cliente
{
    public int ClienteId { get; set; }

    public string? Nombre { get; set; }

    public string? Direccion { get; set; }

    public string? Ciudad { get; set; }

    public string? Provincia { get; set; }

    public string? Telefono { get; set; }

    public string? Cedula { get; set; }

    public string? Pais { get; set; }

    public string? Foto { get; set; }

    public string? IdIdentity { get; set; }

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
