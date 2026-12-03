using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class HistorialReporte
{
    public int HistorialReporteId { get; set; }

    public int ReporteId { get; set; }

    public int? UsuarioId { get; set; }

    public string? EstadoAnterior { get; set; }

    public string EstadoNuevo { get; set; } = null!;

    public string? Comentario { get; set; }

    public DateTime Fecha { get; set; }

    public virtual Reporte Reporte { get; set; } = null!;

    public virtual Usuario? Usuario { get; set; }
}
