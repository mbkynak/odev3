using Firebase.Database.Query;
using odev3.Models;

namespace odev3.Views
{
    public partial class TodoPage : ContentPage
    {
        public TodoPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadTodos();
        }

        private async void LoadTodos()
        {
            var items = await FirebaseHelper.DbClient
                .Child("Todos")
                .OnceAsync<TodoItem>();

            var list = new List<TodoItem>();
            foreach (var item in items)
            {
                var todo = item.Object;
                todo.Key = item.Key; // ID'yi sakla
                list.Add(todo);
            }
            ColTodos.ItemsSource = list;
        }

        private async void Add_Clicked(object sender, EventArgs e)
        {
            // Yeni ekleme için Detay sayfasýna gider
            await Shell.Current.GoToAsync(nameof(TodoDetailPage));
        }

        private async void Edit_Clicked(object sender, EventArgs e)
        {
            var btn = sender as ImageButton;
            var todo = btn.CommandParameter as TodoItem;
            var navParam = new Dictionary<string, object> { { "Item", todo } };
            await Shell.Current.GoToAsync(nameof(TodoDetailPage), navParam);
        }

        private async void Delete_Clicked(object sender, EventArgs e)
        {
            // Silinsin mi onayý
            bool answer = await DisplayAlert("Silinsin mi?", "Bu görevi silmek istediðinize emin misiniz?", "Evet", "Hayýr");
            if (answer)
            {
                var btn = sender as ImageButton;
                var todo = btn.CommandParameter as TodoItem;
                await FirebaseHelper.DbClient.Child("Todos").Child(todo.Key).DeleteAsync();
                LoadTodos();
            }
        }
        private void Refresh_Clicked(object sender, EventArgs e) => LoadTodos();
    }
}