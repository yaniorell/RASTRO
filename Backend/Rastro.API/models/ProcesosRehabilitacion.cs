using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class ProcesosRehabilitacion
{
    public int ProcesoId { get; set; }

    public int AnimalId { get; set; }

    public int? ResponsableUsuarioId { get; set; }

    public string? Objetivo { get; set; }

    public string Etapa { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaCierre { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Animale Animal { get; set; } = null!;

    public virtual ICollection<DestinosFinale> DestinosFinales { get; set; } = new List<DestinosFinale>();

    public virtual ICollection<EvaluacionesRehabilitacion> EvaluacionesRehabilitacions { get; set; } = new List<EvaluacionesRehabilitacion>();

    public virtual Usuario? ResponsableUsuario { get; set; }
}
