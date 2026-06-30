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

        //Metoda OnAppearing odpala się za każdym razem, gdy ekran staje się widoczny
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            //Wyciągamy dane z sesji i wrzucamy na ekran
            WelcomeLabel.Text = $"Cześć, {UserSession.Imie}!";
            BiezacyLabel.Text = UserSession.LimitAktualny.ToString() ;
            ZaleglyLabel.Text = UserSession.LimitZalegly.ToString() ;

            MainContainer.Opacity = 0;
            MainContainer.TranslationY = 30;

            await Task.WhenAll(
                MainContainer.FadeTo(1, 2000, Easing.CubicOut),
                MainContainer.TranslateTo(0, 0,2000, Easing.CubicOut));
        }
        private async void OnRequestVacationClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(NowyWniosekPage));
        }
    }
}
