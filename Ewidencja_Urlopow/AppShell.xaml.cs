namespace Ewidencja_Urlopow
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(NowyWniosekPage), typeof(NowyWniosekPage));
            Routing.RegisterRoute(nameof(HistoriaWnioskowPage), typeof(HistoriaWnioskowPage));
            Routing.RegisterRoute(nameof(PanelKierownikaPage), typeof(PanelKierownikaPage));
        }
    }
}
