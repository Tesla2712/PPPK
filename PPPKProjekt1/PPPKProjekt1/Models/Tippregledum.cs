using System;
using System.Collections.Generic;

namespace PPPKProjekt1.Models;

public partial class Tippregledum
{
    public int Id { get; set; }

    public string Kod { get; set; } = null!;

    public string Naziv { get; set; } = null!;

    public virtual ICollection<Pregled> Pregleds { get; set; } = new List<Pregled>();
}
