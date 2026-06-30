using System;
using System.Collections.Generic;

namespace Ewidencja_Urlopow.Models;

public partial class Tdzialy
{
    public int DzialId { get; set; }

    public string NazwaDzialu { get; set; } = null!;

    public virtual ICollection<Tpracownicy> Tpracownicies { get; set; } = new List<Tpracownicy>();
}
