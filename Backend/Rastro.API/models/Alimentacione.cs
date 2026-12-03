using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class Alimentacione
{
    public int AlimentacionId { get; set; }

    public int AnimalId { get; set; }

    public int CuidadorUsuarioId { get; set; }

    public string TipoAlimento { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public string UnidadMedida { get; set; } = null!;

    public DateTime FechaAlimentacion { get; set; }

    public string? Observaciones { get; set; }

    public virtual Animale Animal { get; set; } = null!;

    public virtual Usuario CuidadorUsuario { get; set; } = null!;
}
