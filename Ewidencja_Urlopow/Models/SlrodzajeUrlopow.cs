using System;
using System.Collections.Generic;

namespace Ewidencja_Urlopow.Models;

public partial class SlrodzajeUrlopow
{
    public int RodzajId { get; set; }

    public string NazwaRodzaju { get; set; } = null!;

    public virtual ICollection<Twnioski> Twnioskis { get; set; } = new List<Twnioski>();
}
