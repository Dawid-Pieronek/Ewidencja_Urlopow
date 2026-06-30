using System;
using System.Collections.Generic;

namespace Ewidencja_Urlopow.Models;

public partial class Tpracownicy
{
    public int PracownikId { get; set; }

    public int DzialId { get; set; }

    public string Imie { get; set; } = null!;

    public string Nazwisko { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Haslo { get; set; } = null!;

    public int LimitAktualny { get; set; }

    public int LimitZalegly { get; set; }

    public bool CzyKierownik { get; set; }

    public virtual Tdzialy Dzial { get; set; } = null!;

    public virtual ICollection<Twnioski> TwnioskiPracowniks { get; set; } = new List<Twnioski>();

    public virtual ICollection<Twnioski> TwnioskiZastepcas { get; set; } = new List<Twnioski>();
}
