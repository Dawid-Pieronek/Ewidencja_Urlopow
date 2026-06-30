using System;
using System.Collections.Generic;

namespace Ewidencja_Urlopow.Models;

public partial class Twnioski
{
    public int WniosekId { get; set; }

    public int PracownikId { get; set; }

    public int? ZastepcaId { get; set; }

    public int RodzajId { get; set; }

    public int StatusId { get; set; }

    public DateOnly DataOd { get; set; }

    public DateOnly DataDo { get; set; }

    public int LiczbaDniRoboczych { get; set; }

    public DateTime DataZlozenia { get; set; }

    public virtual Tpracownicy Pracownik { get; set; } = null!;

    public virtual SlrodzajeUrlopow Rodzaj { get; set; } = null!;

    public virtual Slstatusy Status { get; set; } = null!;

    public virtual Tpracownicy? Zastepca { get; set; }
}
