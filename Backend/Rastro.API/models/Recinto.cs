using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class Recinto
{
    public int RecintoId { get; set; }

    public int OrganizacionId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public int Capacidad { get; set; }

    public string? Ubicacion { get; set; }

    public string Estado { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<AnimalesRecinto> AnimalesRecintos { get; set; } = new List<AnimalesRecinto>();

    public virtual Organizacione Organizacion { get; set; } = null!;
}
