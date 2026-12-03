using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class AsignacionCuidadore
{
    public int AsignacionId { get; set; }

    public int AnimalId { get; set; }

    public int CuidadorUsuarioId { get; set; }

    public DateTime FechaAsignacion { get; set; }

    public DateTime? FechaFinalizacion { get; set; }

    public string Estado { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual Animale Animal { get; set; } = null!;

    public virtual Usuario CuidadorUsuario { get; set; } = null!;
}