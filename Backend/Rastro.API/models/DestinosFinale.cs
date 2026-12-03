using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class DestinosFinale
{
    public int DestinoFinalId { get; set; }

    public int ProcesoId { get; set; }

    public string TipoDestino { get; set; } = null!;

    public string? Detalle { get; set; }

    public int ResponsableUsuarioId { get; set; }

    public DateOnly FechaDestino { get; set; }

    public DateTime FechaRegistro { get; set; }

    public virtual ProcesosRehabilitacion Proceso { get; set; } = null!;

    public virtual Usuario ResponsableUsuario { get; set; } = null!;
}
