using Newtonsoft.Json;
using odev3.Models;

namespace odev3.Views
{
    public partial class NewsPage : ContentPage
    {
        public NewsPage()
        {
            InitializeComponent();
            LoadNews("manset"); // Varsayýlan kategori
        }

        private async void LoadNews(string category)
        {
            try
            {
                string rssUrl = $"https://www.trthaber.com/{category}_articles.rss";
                string apiUrl = $"https://api.rss2json.com/v1/api.json?rss_url={rssUrl}";

                using (var client = new HttpClient())
                {
                    var json = await client.GetStringAsync(apiUrl);
                    dynamic data = JsonConvert.DeserializeObject(json);
                    var newsList = new List<NewsItem>();

                    foreach (var item in data.items)
                    {
                        newsList.Add(new NewsItem
                        {
                            Title = item.title,
                            Link = item.link,
                            Description = item.description, // HTML içeriði
                            Thumbnail = item.enclosure.link
                        });
                    }
                    ColNews.ItemsSource = newsList;
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", "Haberler yüklenemedi: " + ex.Message, "OK");
            }
        }

        private void Category_Clicked(object sender, EventArgs e)
        {
            var btn = sender as Button;
            
            foreach (var child in ((HorizontalStackLayout)btn.Parent).Children)
            {
                if (child is Button b) b.BackgroundColor = Colors.Gray;
            }
            btn.BackgroundColor = Color.FromArgb("#F57C00");

            LoadNews(btn.CommandParameter.ToString());
        }

       
        private async void OnNewsTapped(object sender, TappedEventArgs e)
        {
            // Týklanan öðeyi parametreden alýyoruz
            var selectedNews = e.Parameter as NewsItem;

            if (selectedNews != null)
            {
                
                var frame = sender as Frame;
                await frame.FadeTo(0.5, 100);
                await frame.FadeTo(1, 100);

                // Detay sayfasýna yönlendir
                var navigationParameter = new Dictionary<string, object>
        {
            { "NewsItem", selectedNews }
        };

                await Shell.Current.GoToAsync(nameof(NewsDetailPage), navigationParameter);
            }
        }
    }
}