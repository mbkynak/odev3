using odev3;

namespace odev3
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            FirebaseHelper.Initialize(); // Firebase başlat
            MainPage = new AppShell();
        }
    }
}