using odev3.Models;
using System.Text.Json;

namespace odev3.Views
{
    public partial class WeatherPage : ContentPage
    {
        List<WeatherCity> Cities = new List<WeatherCity>();
        string filePath => Path.Combine(FileSystem.AppDataDirectory, "cities.json");

        public WeatherPage()
        {
            InitializeComponent();
            LoadCities();
        }

        private async void LoadCities()
        {
            if (File.Exists(filePath))
            {
                var json = await File.ReadAllTextAsync(filePath);
                Cities = JsonSerializer.Deserialize<List<WeatherCity>>(json);
                ColWeather.ItemsSource = null;
                ColWeather.ItemsSource = Cities;
            }
        }

        private async void SaveCities()
        {
            var json = JsonSerializer.Serialize(Cities);
            await File.WriteAllTextAsync(filePath, json);
        }

        private void AddCity_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EntCity.Text)) return;
            Cities.Add(new WeatherCity { Name = EntCity.Text });
            SaveCities();
            LoadCities();
            EntCity.Text = "";
        }

        private void DeleteCity_Clicked(object sender, EventArgs e)
        {
            var btn = sender as ImageButton;
            var cityName = btn.CommandParameter.ToString();
            var item = Cities.FirstOrDefault(x => x.Name == cityName);
            if (item != null)
            {
                Cities.Remove(item);
                SaveCities();
                LoadCities();
            }
        }
        private void Refresh_Clicked(object sender, EventArgs e) => LoadCities();
    }
}