using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ewidencja_Urlopow.Models
{
  public static class UserSession
    {
        public static int PracownikId { get; set; }
        public static string? Imie { get; set; }
        public static string? Nazwisko { get; set; } = string.Empty;
        public static int LimitAktualny { get; set; }
        public static int LimitZalegly { get; set; }
        public static bool CzyKierownik { get; set; }

        //Metoda do czyszczenia sesji
        public static void Wyloguj()
        {
            PracownikId = 0;
            Imie = string.Empty;
            Nazwisko = string.Empty;
            LimitAktualny = 0;
            LimitZalegly = 0;
            CzyKierownik = false;
        }
    }
}
