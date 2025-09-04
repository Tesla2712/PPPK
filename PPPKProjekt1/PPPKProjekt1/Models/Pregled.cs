using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding;
namespace PPPKProjekt1.Models;

public partial class Pregled
{
    public int Id { get; set; }

    public int Pacijentid { get; set; }

    public DateTime Datumvrijeme { get; set; }

    public int Tippregledaid { get; set; }

    public string? Napomena { get; set; }

    public virtual ICollection<Dokument> Dokuments { get; set; } = new List<Dokument>();
    
    public virtual Pacijent? Pacijent { get; set; } = null!;
    
    public virtual Tippregledum? Tippregleda { get; set; } = null!;
}
