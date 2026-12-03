using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class Campana
{
    public int CampanaId { get; set; }

    public int OrganizacionId { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? Tipo { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public string Estado { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public virtual Organizacione Organizacion { get; set; } = null!;
}
