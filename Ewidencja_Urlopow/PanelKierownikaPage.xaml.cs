using Ewidencja_Urlopow.Models;

namespace Ewidencja_Urlopow;

public partial class PanelKierownikaPage : ContentPage
{
    public PanelKierownikaPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        WczytajWnioski();
    }

    private void WczytajWnioski()
    {
        using var db = new EwidencjaUrlopowDbContext();

        var oczekujaceWnioski = db.Twnioskis.Where(w => w.StatusId == 1).ToList();
        var pracownicy = db.Tpracownicies.ToList();
        var rodzaje = db.SlrodzajeUrlopows.ToList();

        if (oczekujaceWnioski.Count == 0)
        {
            BrakWnioskowLabel.IsVisible = true;
            WnioskiCollectionView.IsVisible = false;
            return;
        }

        BrakWnioskowLabel.IsVisible = false;
        WnioskiCollectionView.IsVisible = true;

        var listaWidokow = oczekujaceWnioski.Select(w =>
        {
            var pracownik = pracownicy.FirstOrDefault(p => p.PracownikId == w.PracownikId);
            var rodzaj = rodzaje.FirstOrDefault(r => r.RodzajId == w.RodzajId);

            DateTime start = w.DataOd.ToDateTime(TimeOnly.MinValue);
            DateTime end = w.DataDo.ToDateTime(TimeOnly.MinValue);

            return new WniosekWidok
            {
                WniosekId = w.WniosekId,
                PracownikId = w.PracownikId, 
                ImieINazwisko = $"{pracownik?.Imie} {pracownik?.Nazwisko}",
                Rodzaj = rodzaj?.NazwaRodzaju ?? "Nieznany",
                Okres = $"{w.DataOd:dd.MM.yyyy} — {w.DataDo:dd.MM.yyyy}",
                DniRobocze = ObliczDniRobocze(start, end)
            };
        }).ToList();

        WnioskiCollectionView.ItemsSource = listaWidokow;
    }

    private async void OnAkceptujClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var wniosekWidok = (WniosekWidok)button.BindingContext;

        bool potw = await DisplayAlert("Potwierdzenie", $"Czy na pewno chcesz zaakceptowaæ ten urlop ({wniosekWidok.DniRobocze} dni)?", "Tak", "Anuluj");
        if (!potw) return;

        using var db = new EwidencjaUrlopowDbContext();

        var wniosekDb = db.Twnioskis.FirstOrDefault(w => w.WniosekId == wniosekWidok.WniosekId);
        if (wniosekDb != null) wniosekDb.StatusId = 2;

        var pracownikDb = db.Tpracownicies.FirstOrDefault(p => p.PracownikId == wniosekWidok.PracownikId);
        if (pracownikDb != null && wniosekWidok.Rodzaj.Contains("Wypoczynkowy"))
        {
            if (pracownikDb.LimitZalegly >= wniosekWidok.DniRobocze)
            {
                pracownikDb.LimitZalegly -= wniosekWidok.DniRobocze; 
            }
            else
            {
                int reszta = wniosekWidok.DniRobocze - pracownikDb.LimitZalegly;
                pracownikDb.LimitZalegly = 0; 
                pracownikDb.LimitAktualny -= reszta; 
            }
        }

        await db.SaveChangesAsync();
        WczytajWnioski(); 
    }

    private async void OnOdrzucClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var wniosekWidok = (WniosekWidok)button.BindingContext;

        bool potw = await DisplayAlert("Potwierdzenie", "Czy na pewno chcesz odrzuciæ ten wniosek?", "Tak", "Anuluj");
        if (!potw) return;

        using var db = new EwidencjaUrlopowDbContext();
        var wniosekDb = db.Twnioskis.FirstOrDefault(w => w.WniosekId == wniosekWidok.WniosekId);
        if (wniosekDb != null) wniosekDb.StatusId = 3; 

        await db.SaveChangesAsync();
        WczytajWnioski(); 
    }

    private int ObliczDniRobocze(DateTime start, DateTime end)
    {
        int dni = 0;
        for (DateTime date = start; date <= end; date = date.AddDays(1))
        {
            if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                dni++;
        }
        return dni;
    }
}

public class WniosekWidok
{
    public int WniosekId { get; set; }
    public int PracownikId { get; set; }
    public string ImieINazwisko { get; set; }
    public string Rodzaj { get; set; }
    public string Okres { get; set; }
    public int DniRobocze { get; set; }
}