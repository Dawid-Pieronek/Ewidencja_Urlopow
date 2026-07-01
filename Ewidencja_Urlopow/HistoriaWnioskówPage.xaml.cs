using Ewidencja_Urlopow.Models;

namespace Ewidencja_Urlopow;

public partial class HistoriaWnioskowPage : ContentPage
{
    public HistoriaWnioskowPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        WczytajHistorieWnioskow();
    }

    private void WczytajHistorieWnioskow()
    {
        try
        {
            using var db = new EwidencjaUrlopowDbContext();

            var wnioskiPracownika = db.Twnioskis
                                      .Where(w => w.PracownikId == UserSession.PracownikId)
                                      .ToList();

            if (wnioskiPracownika.Count == 0)
            {
                BrakWnioskowLabel.IsVisible = true;
                WnioskiCollectionView.IsVisible = false;
                return;
            }

            BrakWnioskowLabel.IsVisible = false;
            WnioskiCollectionView.IsVisible = true;

            var rodzaje = db.SlrodzajeUrlopows.ToList();

            var daneDoWyswietlenia = wnioskiPracownika.Select(w =>
            {
                // Szukamy nazwy rodzaju urlopu po ID
                var rId = rodzaje.FirstOrDefault(r => r.RodzajId == w.RodzajId);
                string nazwaRodzaju = rId != null ? rId.NazwaRodzaju : "Urlop";

                string statusTekst = "Oczekujący";
                string kolorTla = "#E8F4FD";    
                string kolorTekstu = "#2980B9";  

                if (w.StatusId == 2)
                {
                    statusTekst = "Zaakceptowany";
                    kolorTla = "#E8F8F5";     
                    kolorTekstu = "#27AE60";  
                }
                else if (w.StatusId == 3)
                {
                    statusTekst = "Odrzucony";
                    kolorTla = "#FDEDEC";    
                    kolorTekstu = "#C0392B"; 
                }

                return new
                {
                    Rodzaj = nazwaRodzaju,
                    Okres = $"{w.DataOd:dd.MM.yyyy} — {w.DataDo:dd.MM.yyyy}",
                    Status = statusTekst,
                    StatusKolor = Color.FromArgb(kolorTla),
                    StatusTekstKolor = Color.FromArgb(kolorTekstu)
                };
            }).ToList();

            WnioskiCollectionView.ItemsSource = daneDoWyswietlenia;
        }
        catch (Exception ex)
        {
            DisplayAlert("Błąd bazy danych", "Nie udało się wczytać historii: " + ex.Message, "OK");
        }
    }
}