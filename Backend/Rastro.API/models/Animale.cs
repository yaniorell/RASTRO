using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class Animale
{
    public int AnimalId { get; set; }

    public int OrganizacionId { get; set; }

    public int? EspecieId { get; set; }

    public string? CodigoInterno { get; set; }

    public string? Nombre { get; set; }

    public string Sexo { get; set; } = null!;

    public string? EdadAproximada { get; set; }

    public DateOnly FechaIngreso { get; set; }

    public string? OrigenIngreso { get; set; }

    public string? DescripcionRescate { get; set; }

    public string EstadoGeneral { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual ICollection<Alimentacione> Alimentaciones { get; set; } = new List<Alimentacione>();

    public virtual ICollection<AnimalesRecinto> AnimalesRecintos { get; set; } = new List<AnimalesRecinto>();

    public virtual ICollection<AsignacionCuidadore> AsignacionCuidadores { get; set; } = new List<AsignacionCuidadore>();

    public virtual ICollection<AtencionesVeterinaria> AtencionesVeterinaria { get; set; } = new List<AtencionesVeterinaria>();

    public virtual ICollection<Cuidado> Cuidados { get; set; } = new List<Cuidado>();

    public virtual Especy? Especie { get; set; }

    public virtual Organizacione Organizacion { get; set; } = null!;

    public virtual ICollection<ProcesosRehabilitacion> ProcesosRehabilitacions { get; set; } = new List<ProcesosRehabilitacion>();

    public virtual ICollection<Reporte> Reportes { get; set; } = new List<Reporte>();
}
