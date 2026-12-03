using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class AtencionesVeterinaria
{
    public int AtencionId { get; set; }

    public int AnimalId { get; set; }

    public int VeterinarioUsuarioId { get; set; }

    public DateTime FechaAtencion { get; set; }

    public string Tipo { get; set; } = null!;

    public string? Diagnostico { get; set; }

    public string? Tratamiento { get; set; }

    public string? Medicamentos { get; set; }

    public string? Observaciones { get; set; }

    public bool Corregida { get; set; }

    public int? CorregidaPorUsuarioId { get; set; }

    public DateTime? FechaCorreccion { get; set; }

    public string? MotivoCorreccion { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Animale Animal { get; set; } = null!;

    public virtual Usuario? CorregidaPorUsuario { get; set; }

    public virtual Usuario VeterinarioUsuario { get; set; } = null!;
}
