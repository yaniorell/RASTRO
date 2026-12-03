using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class Cuidado
{
    public int CuidadoId { get; set; }

    public int AnimalId { get; set; }

    public int CuidadorUsuarioId { get; set; }

    public DateTime FechaCuidado { get; set; }

    public string Tipo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Corregido { get; set; }

    public int? CorregidoPorUsuarioId { get; set; }

    public DateTime? FechaCorreccion { get; set; }

    public string? MotivoCorreccion { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Animale Animal { get; set; } = null!;

    public virtual Usuario? CorregidoPorUsuario { get; set; }

    public virtual Usuario CuidadorUsuario { get; set; } = null!;
}
