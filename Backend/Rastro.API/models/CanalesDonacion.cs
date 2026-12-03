using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class CanalesDonacion
{
    public int CanalDonacionId { get; set; }

    public int OrganizacionId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string EnlaceOficial { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual Organizacione Organizacion { get; set; } = null!;
}
