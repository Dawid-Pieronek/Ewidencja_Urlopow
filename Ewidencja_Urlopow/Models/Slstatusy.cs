using System;
using System.Collections.Generic;

namespace Ewidencja_Urlopow.Models;

public partial class Slstatusy
{
    public int StatusId { get; set; }

    public string NazwaStatusu { get; set; } = null!;

    public virtual ICollection<Twnioski> Twnioskis { get; set; } = new List<Twnioski>();
}
