using System;
using System.Collections.Generic;

namespace PPPKProjekt1.Models;

public partial class Pacijent
{
    public int Id { get; set; }

    public string Ime { get; set; } = null!;

    public string Prezime { get; set; } = null!;

    public string Oib { get; set; } = null!;

    public DateOnly Datumrodenja { get; set; }

    public string Spol { get; set; } = null!;

    public virtual ICollection<Povijestbolesti> Povijestbolestis { get; set; } = new List<Povijestbolesti>();

    public virtual ICollection<Pregled> Pregleds { get; set; } = new List<Pregled>();

    public virtual ICollection<Recept> Recepts { get; set; } = new List<Recept>();
}
