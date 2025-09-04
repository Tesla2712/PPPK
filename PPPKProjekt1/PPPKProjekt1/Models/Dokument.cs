using System;
using System.Collections.Generic;

namespace PPPKProjekt1.Models;

public partial class Dokument
{
    public int Id { get; set; }

    public int Pregledid { get; set; }

    public string? Naziv { get; set; }

    public string? Putanja { get; set; } = null!;

    public string? Vrsta { get; set; }

    public int? Velicina { get; set; }

    public DateTime? Datumdodavanja { get; set; }

    public virtual Pregled? Pregled { get; set; } = null!;
}
