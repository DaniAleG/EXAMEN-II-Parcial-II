using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MoldeMVC_Core.Models;
   
public partial class Proveedor
{
    [Key]
    public int CodigoProveedor { get; set; }

    public string NombreProveedor { get; set; } = null!;

    public string Ciudad { get; set; } = null!;

    public bool Estado { get; set; }

    public string Email { get; set; } = null!;

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
