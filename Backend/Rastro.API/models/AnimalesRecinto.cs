using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class AnimalesRecinto
{
    public int AsignacionRecintoId { get; set; }

    public int AnimalId { get; set; }

    public int RecintoId { get; set; }

    public DateTime FechaIngreso { get; set; }

    public DateTime? FechaSalida { get; set; }

    public string? Observaciones { get; set; }

    public virtual Animale Animal { get; set; } = null!;

    public virtual Recinto Recinto { get; set; } = null!;
}
