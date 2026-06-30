using Ewidencja_Urlopow.Models;

namespace Ewidencja_Urlopow;

public partial class NowyWniosekPage : ContentPage
{
    public NowyWniosekPage()
    {
        InitializeComponent();
    }

    // Ta metoda odpala siê tu¿ przed tym, jak u¿ytkownik zobaczy ekran
    protected override void OnAppearing()
    {
        base.OnAppearing();
        WczytajDaneZSql();
    }

    private void WczytajDaneZSql()
    {
        try
        {
            using var db = new EwidencjaUrlopowDbContext();

            // Pobieramy dane
            var rodzaje = db.SlrodzajeUrlopows.ToList();
            var pracownicy = db.Tpracownicies
                               .Where(p => p.PracownikId != UserSession.PracownikId)
                               .ToList();

            // Podpinamy urlopy
            RodzajUrlopuPicker.ItemsSource = rodzaje;
            RodzajUrlopuPicker.ItemDisplayBinding = new Binding("NazwaRodzaju");

            // Podpinamy zastêpców
            ZastepcaPicker.ItemsSource = pracownicy;
            ZastepcaPicker.ItemDisplayBinding = new Binding("Nazwisko");
        }
        catch (Exception ex)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                DisplayAlert("B³¹d bazy", "Coœ posz³o nie tak przy pobieraniu: " + ex.Message, "OK");
            });
        }
    }
    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        var wybranyRodzaj = (SlrodzajeUrlopow)RodzajUrlopuPicker.SelectedItem;
        var dataOd = DataOdPicker.Date;
        var dataDo = DataDoPicker.Date;

        // Zabezpieczenie: czy wybrano rodzaj urlopu?
        if (wybranyRodzaj == null)
        {
            await DisplayAlert("Brak danych", "Proszê wybraæ rodzaj urlopu z listy.", "OK");
            return;
        }

        // Zabezpieczenie: czy daty maj¹ sens?
        if (dataOd > dataDo)
        {
            await DisplayAlert("B³¹d daty", "Data pocz¹tkowa nie mo¿e byæ póŸniejsza ni¿ data koñcowa.", "OK");
            return;
        }

        int dniRobocze = ObliczDniRobocze(dataOd, dataDo);

        if (dniRobocze == 0)
        {
            await DisplayAlert("Uwaga", "Wybrany zakres dat obejmuje wy³¹cznie weekendy.", "OK");
            return;
        }

        int dostepnyLimit = UserSession.LimitAktualny + UserSession.LimitZalegly;

        if (wybranyRodzaj.NazwaRodzaju.Contains("Wypoczynkowy") && dniRobocze > dostepnyLimit)
        {
            await DisplayAlert("Odmowa", $"Próbujesz wzi¹æ {dniRobocze} dni, ale Twój ³¹czny limit to tylko {dostepnyLimit} dni.", "OK");
            return;
        }

        bool potwierdzenie = await DisplayAlert("Podsumowanie wniosku",
            $"Rodzaj: {wybranyRodzaj.NazwaRodzaju}\n" +
            $"Termin: {dataOd:dd.MM.yyyy} - {dataDo:dd.MM.yyyy}\n" +
            $"Wykorzystane dni: {dniRobocze}\n\n" +
            "Czy na pewno chcesz z³o¿yæ ten wniosek?", "Tak, wyœlij", "Anuluj");

        if (potwierdzenie)
        {
            if (potwierdzenie)
            {
                try
                {
                    using var db = new EwidencjaUrlopowDbContext();

                    var nowyWniosek = new Twnioski
                    {
                        PracownikId = UserSession.PracownikId, // Bierzemy z naszej sesji
                        RodzajId = wybranyRodzaj.RodzajId,     // ID z wybranej opcji z listy
                        DataOd = DateOnly.FromDateTime(dataOd),
                        DataDo = DateOnly.FromDateTime(dataDo),
                        ZastepcaId = (ZastepcaPicker.SelectedItem as Tpracownicy)?.PracownikId,
                        // Zak³adamy, ¿e nowo dodany wniosek dostaje domyœlnie status "Oczekuj¹cy"
                        StatusId = 1
                    };

                    db.Twnioskis.Add(nowyWniosek);
                    await db.SaveChangesAsync();

                    await DisplayAlert("Sukces!", "Twój wniosek zosta³ przes³any i czeka na akceptacjê kierownika.", "OK");

                    await Shell.Current.GoToAsync("..");
                }
                catch (Exception ex)
                {
                    await DisplayAlert("B³¹d zapisu", "Nie uda³o siê zapisaæ wniosku: " + ex.Message, "OK");
                }
            }
        }
    }

    private int ObliczDniRobocze(DateTime start, DateTime end)
    {
        int dni = 0;
        // Pêtla "idzie" dzieñ po dniu od daty startu do daty koñca
        for (DateTime date = start; date <= end; date = date.AddDays(1))
        {
            if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
            {
                dni++;
            }
        }
        return dni;
    }
}