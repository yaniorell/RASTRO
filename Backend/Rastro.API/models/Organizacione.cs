using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class Organizacione
{
    public int OrganizacionId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? CorreoContacto { get; set; }

    public string? Telefono { get; set; }

    public string? Ciudad { get; set; }

    public string? Direccion { get; set; }

    public string? SitioWeb { get; set; }

    public string EstadoRevision { get; set; } = null!;

    public bool PerfilPublicado { get; set; }

    public bool Activa { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual ICollection<Animale> Animales { get; set; } = new List<Animale>();

    public virtual ICollection<Campana> Campanas { get; set; } = new List<Campana>();

    public virtual ICollection<CanalesDonacion> CanalesDonacions { get; set; } = new List<CanalesDonacion>();

    public virtual ICollection<MiembrosOrganizacion> MiembrosOrganizacions { get; set; } = new List<MiembrosOrganizacion>();

    public virtual ICollection<NecesidadesOrganizacion> NecesidadesOrganizacions { get; set; } = new List<NecesidadesOrganizacion>();

    public virtual ICollection<Publicacione> Publicaciones { get; set; } = new List<Publicacione>();

    public virtual ICollection<Recinto> Recintos { get; set; } = new List<Recinto>();

    public virtual ICollection<Reporte> Reportes { get; set; } = new List<Reporte>();
}
