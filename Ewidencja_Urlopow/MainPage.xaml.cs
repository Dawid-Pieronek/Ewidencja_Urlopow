using Ewidencja_Urlopow.Models;
using System.Threading.Tasks;

namespace Ewidencja_Urlopow
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            WelcomeLabel.Text = $"Cześć, {UserSession.Imie}!";
            BiezacyLabel.Text = UserSession.LimitAktualny.ToString();
            ZaleglyLabel.Text = UserSession.LimitZalegly.ToString();

            if (UserSession.CzyKierownik)
            {
                BtnPanelKierownika.IsVisible = true;
            }
            else
            {
                BtnPanelKierownika.IsVisible = false;
            }

            MainContainer.Opacity = 0;
            MainContainer.TranslationY = 30;

            await Task.WhenAll(
                MainContainer.FadeTo(1, 2000, Easing.CubicOut),
                MainContainer.TranslateTo(0, 0, 2000, Easing.CubicOut));
        }

        private async void OnRequestVacationClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(NowyWniosekPage));
        }

        private async void OnHistoryClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(HistoriaWnioskowPage));
        }

        private async void OnPanelKierownikaClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(PanelKierownikaPage));
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            bool potw = await DisplayAlert("Wylogowanie", "Czy na pewno chcesz się wylogować?", "Tak", "Anuluj");
            if (!potw) return;

            UserSession.PracownikId = 0;
            UserSession.Imie = string.Empty;
            UserSession.LimitAktualny = 0;
            UserSession.LimitZalegly = 0;
            UserSession.CzyKierownik = false;

            await Shell.Current.Navigation.PopToRootAsync();
        }
    }
}
