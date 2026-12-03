using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class Reporte
{
    public int ReporteId { get; set; }

    public Guid SeguimientoCodigo { get; set; }

    public int? CiudadanoUsuarioId { get; set; }

    public int? OrganizacionId { get; set; }

    public int? AnimalId { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? UbicacionReferencia { get; set; }

    public decimal? Latitud { get; set; }

    public decimal? Longitud { get; set; }

    public string Estado { get; set; } = null!;

    public int? RevisorUsuarioId { get; set; }

    public string? DecisionRevision { get; set; }

    public DateTime FechaReporte { get; set; }

    public DateTime? FechaRevision { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual Animale? Animal { get; set; }

    public virtual Usuario? CiudadanoUsuario { get; set; }

    public virtual ICollection<HistorialReporte> HistorialReportes { get; set; } = new List<HistorialReporte>();

    public virtual Organizacione? Organizacion { get; set; }

    public virtual Usuario? RevisorUsuario { get; set; }
}
