using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class NecesidadesOrganizacion
{
    public int NecesidadId { get; set; }

    public int OrganizacionId { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Cubierta { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Organizacione Organizacion { get; set; } = null!;
}
