using odev3.Views;

namespace odev3
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Rotaları kaydet
            Routing.RegisterRoute(nameof(NewsDetailPage), typeof(NewsDetailPage));
            Routing.RegisterRoute(nameof(TodoDetailPage), typeof(TodoDetailPage));
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Hataları önlemek için try-catch bloğu
            try
            {
                await CheckLogin();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Login Hatası: " + ex.Message);
            }
        }

        private async Task CheckLogin()
        {
            // Kullanıcı girişi yoksa
            if (FirebaseHelper.UserUserCredential == null)
            {
                // UI Thread üzerinde güvenli işlem
                Dispatcher.Dispatch(async () =>
                {
                    await Task.Delay(200);
                   
                    await Shell.Current.GoToAsync(nameof(LoginPage));
                });
            }
        }

        private async void Logout_Clicked(object sender, EventArgs e)
        {
            FirebaseHelper.UserUserCredential = null;
            // Çıkış yaparken de aynı şekilde
            await Shell.Current.GoToAsync(nameof(LoginPage));
        }
    }
}