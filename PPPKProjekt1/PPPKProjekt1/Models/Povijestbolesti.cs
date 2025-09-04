using System;
using System.Collections.Generic;

namespace PPPKProjekt1.Models;

public partial class Povijestbolesti
{
    public int Id { get; set; }

    public int Pacijentid { get; set; }

    public string Nazivbolesti { get; set; } = null!;

    public DateOnly? Pocetak { get; set; }

    public DateOnly? Kraj { get; set; }

    public virtual Pacijent? Pacijent { get; set; } = null!;
}
