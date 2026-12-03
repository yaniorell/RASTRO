using System;
using System.Collections.Generic;

namespace Rastro.API.Models;

public partial class Especy
{
    public int EspecieId { get; set; }

    public string NombreComun { get; set; } = null!;

    public string? NombreCientifico { get; set; }

    public virtual ICollection<Animale> Animales { get; set; } = new List<Animale>();
}
