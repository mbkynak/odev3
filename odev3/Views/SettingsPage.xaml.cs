namespace odev3.Views
{
    public partial class SettingsPage : ContentPage
    {
        public SettingsPage()
        {
            InitializeComponent();
            if (Application.Current.UserAppTheme == AppTheme.Dark)
                SwTheme.IsToggled = true;
        }

        private void SwTheme_Toggled(object sender, ToggledEventArgs e)
        {
            if (e.Value)
                Application.Current.UserAppTheme = AppTheme.Dark;
            else
                Application.Current.UserAppTheme = AppTheme.Light;
        }
    }
}