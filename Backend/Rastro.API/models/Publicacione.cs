using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class Publicacione
{
    public int PublicacionId { get; set; }

    public int OrganizacionId { get; set; }

    public int AutorUsuarioId { get; set; }

    public string Titulo { get; set; } = null!;

    public string Contenido { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public DateTime? FechaPublicacion { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual Usuario AutorUsuario { get; set; } = null!;

    public virtual Organizacione Organizacion { get; set; } = null!;
}
