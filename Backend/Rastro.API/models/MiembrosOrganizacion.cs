using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class MiembrosOrganizacion
{
    public int MiembroId { get; set; }

    public int UsuarioId { get; set; }

    public int OrganizacionId { get; set; }

    public int RolId { get; set; }

    public string EstadoMembresia { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public DateTime? FechaBaja { get; set; }

    public string? MotivoBaja { get; set; }

    public DateTime FechaUltimoCambio { get; set; }

    public int? CambiadoPorUsuarioId { get; set; }

    public virtual Usuario? CambiadoPorUsuario { get; set; }

    public virtual Organizacione Organizacion { get; set; } = null!;

    public virtual Role Rol { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
