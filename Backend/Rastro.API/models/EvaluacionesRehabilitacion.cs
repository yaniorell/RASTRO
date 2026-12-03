using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class EvaluacionesRehabilitacion
{
    public int EvaluacionId { get; set; }

    public int ProcesoId { get; set; }

    public int EvaluadorUsuarioId { get; set; }

    public DateTime FechaEvaluacion { get; set; }

    public string? Avance { get; set; }

    public string? Resultado { get; set; }

    public virtual Usuario EvaluadorUsuario { get; set; } = null!;

    public virtual ProcesosRehabilitacion Proceso { get; set; } = null!;
}
