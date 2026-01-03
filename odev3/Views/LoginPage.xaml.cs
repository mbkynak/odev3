using Firebase.Auth;
namespace odev3.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }
        private async void BtnLogin_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(EntEmail.Text) || string.IsNullOrEmpty(EntPassword.Text))
            {
                await DisplayAlert("Hata", "Alanlar boþ olamaz", "OK"); return;
            }
            ActIndicator.IsVisible = true; ActIndicator.IsRunning = true;
            try
            {
                FirebaseHelper.UserUserCredential = await FirebaseHelper.AuthClient.SignInWithEmailAndPasswordAsync(EntEmail.Text, EntPassword.Text);
                await Shell.Current.GoToAsync("//HomePage");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", "Giriþ baþarýsýz: " + ex.Message, "OK");
            }
            finally { ActIndicator.IsVisible = false; }
        }
        private async void BtnRegister_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(EntEmail.Text) || string.IsNullOrEmpty(EntPassword.Text))
            {
                await DisplayAlert("Hata", "Alanlar boþ olamaz", "OK"); return;
            }
            ActIndicator.IsVisible = true; ActIndicator.IsRunning = true;
            try
            {
                await FirebaseHelper.AuthClient.CreateUserWithEmailAndPasswordAsync(EntEmail.Text, EntPassword.Text);
                await DisplayAlert("Baþarýlý", "Kayýt olundu, giriþ yapýn.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", "Kayýt baþarýsýz: " + ex.Message, "OK");
            }
            finally { ActIndicator.IsVisible = false; }
        }
    }
}