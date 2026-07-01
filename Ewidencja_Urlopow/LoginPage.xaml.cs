using Ewidencja_Urlopow.Models;

namespace Ewidencja_Urlopow;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    //Tylko po klikniêciu zaloguj siê
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // Po³¹czenie z baz¹
        using var db = new EwidencjaUrlopowDbContext();

        //Szukanie pracownika wpisanego w pole tekstowe
        var user = db.Tpracownicies.FirstOrDefault(p => p.Email == EmailEntry.Text && p.Haslo == PasswordEntry.Text);

        //Sprawdzenie wyniku
        if (user != null)
        {
            UserSession.PracownikId = user.PracownikId;
            UserSession.CzyKierownik = user.CzyKierownik;
            UserSession.Imie = user.Imie;
            UserSession.Nazwisko = user.Nazwisko;
            UserSession.LimitAktualny = user.LimitAktualny;
            UserSession.LimitZalegly = user.LimitZalegly;
            UserSession.CzyKierownik = user.CzyKierownik;

            //Przeniesienie u¿ytkownika na ekran g³ówny
            await Shell.Current.GoToAsync(nameof(MainPage));
        }
        else
        {
            //B³¹d
            ErrorLabel.TextColor = Colors.Red;
            ErrorLabel.Text = "B³êdny e-mail lub has³o!";
        }
    }
}