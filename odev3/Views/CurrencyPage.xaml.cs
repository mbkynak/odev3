namespace odev3.Views
{
    public partial class CurrencyPage : ContentPage
    {
        public CurrencyPage()
        {
            InitializeComponent();
            LoadData();
        }
        private async void LoadData()
        {
            Loader.IsVisible = true;
            ColKurlar.IsVisible = false;
            //TRY-CATCH ÝLE HATALARI KONTROL EDÝYORUM.
            try
            {
                ColKurlar.ItemsSource = await FirebaseHelper.GetCurrenciesAsync();
                ColKurlar.IsVisible = true;
            }
            catch { await DisplayAlert("Hata", "Veri çekilemedi", "OK"); }
            finally { Loader.IsVisible = false; }
        }
        private void Refresh_Clicked(object sender, EventArgs e) => LoadData();
    }
}