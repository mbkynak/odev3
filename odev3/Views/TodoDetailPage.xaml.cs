using Firebase.Database.Query;
using odev3.Models;

namespace odev3.Views
{
    [QueryProperty(nameof(Todo), "Item")]
    public partial class TodoDetailPage : ContentPage
    {
        TodoItem _todo;
        bool isEdit = false;

        public TodoItem Todo
        {
            get => _todo;
            set
            {
                _todo = value;
                if (_todo != null)
                {
                    isEdit = true;
                    EntBaslik.Text = _todo.Baslik;
                    EdtDetay.Text = _todo.Detay;
                    ChkYapildi.IsChecked = _todo.YapildiMi;
                }
            }
        }

        public TodoDetailPage()
        {
            InitializeComponent();
        }

        private async void Save_Clicked(object sender, EventArgs e)
        {
            var todo = new TodoItem
            {
                Baslik = EntBaslik.Text,
                Detay = EdtDetay.Text,
                Tarih = DpTarih.Date.Value.ToString("dd.MM.yyyy"),
                Saat = TpSaat.Time.ToString(),
                YapildiMi = ChkYapildi.IsChecked
            };

            if (isEdit)
            {
                // Güncelleme
                await FirebaseHelper.DbClient.Child("Todos").Child(_todo.Key).PutAsync(todo);
            }
            else
            {
                // Yeni Ekleme
                await FirebaseHelper.DbClient.Child("Todos").PostAsync(todo);
            }

            await Shell.Current.GoToAsync("..");
        }
    }
}