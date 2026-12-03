using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class Usuario
{
    public int UsuarioId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string? CorreoNormalizado { get; set; }

    public string HashContrasena { get; set; } = null!;

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual ICollection<Alimentacione> Alimentaciones { get; set; } = new List<Alimentacione>();

    public virtual ICollection<AsignacionCuidadore> AsignacionCuidadores { get; set; } = new List<AsignacionCuidadore>();

    public virtual ICollection<AtencionesVeterinaria> AtencionesVeterinariaCorregidaPorUsuarios { get; set; } = new List<AtencionesVeterinaria>();

    public virtual ICollection<AtencionesVeterinaria> AtencionesVeterinariaVeterinarioUsuarios { get; set; } = new List<AtencionesVeterinaria>();

    public virtual ICollection<Cuidado> CuidadoCorregidoPorUsuarios { get; set; } = new List<Cuidado>();

    public virtual ICollection<Cuidado> CuidadoCuidadorUsuarios { get; set; } = new List<Cuidado>();

    public virtual ICollection<DestinosFinale> DestinosFinales { get; set; } = new List<DestinosFinale>();

    public virtual ICollection<EvaluacionesRehabilitacion> EvaluacionesRehabilitacions { get; set; } = new List<EvaluacionesRehabilitacion>();

    public virtual ICollection<HistorialReporte> HistorialReportes { get; set; } = new List<HistorialReporte>();

    public virtual ICollection<MiembrosOrganizacion> MiembrosOrganizacionCambiadoPorUsuarios { get; set; } = new List<MiembrosOrganizacion>();

    public virtual ICollection<MiembrosOrganizacion> MiembrosOrganizacionUsuarios { get; set; } = new List<MiembrosOrganizacion>();

    public virtual ICollection<ProcesosRehabilitacion> ProcesosRehabilitacions { get; set; } = new List<ProcesosRehabilitacion>();

    public virtual ICollection<Publicacione> Publicaciones { get; set; } = new List<Publicacione>();

    public virtual ICollection<Reporte> ReporteCiudadanoUsuarios { get; set; } = new List<Reporte>();

    public virtual ICollection<Reporte> ReporteRevisorUsuarios { get; set; } = new List<Reporte>();

    public virtual ICollection<UsuariosRolesGlobale> UsuariosRolesGlobales { get; set; } = new List<UsuariosRolesGlobale>();
}
