using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class UsuariosRolesGlobale
{
    public int UsuarioId { get; set; }

    public int RolId { get; set; }

    public DateTime FechaAsignacion { get; set; }

    public int? AsignadoPorUsuarioId { get; set; }

    public virtual Role Rol { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
