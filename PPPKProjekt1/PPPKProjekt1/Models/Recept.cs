using System;
using System.Collections.Generic;

namespace PPPKProjekt1.Models;

public partial class Recept
{
    public int Id { get; set; }

    public int Pacijentid { get; set; }

    public DateOnly Datum { get; set; }

    public string Sadrzaj { get; set; } = null!;

    public virtual Pacijent? Pacijent { get; set; } = null!;
}
