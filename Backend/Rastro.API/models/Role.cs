using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class Role
{
    public int RolId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string Ambito { get; set; } = null!;

    public virtual ICollection<MiembrosOrganizacion> MiembrosOrganizacions { get; set; } = new List<MiembrosOrganizacion>();

    public virtual ICollection<UsuariosRolesGlobale> UsuariosRolesGlobales { get; set; } = new List<UsuariosRolesGlobale>();
}
