using odev3.Models;

namespace odev3.Views
{
    [QueryProperty(nameof(News), "NewsItem")]
    public partial class NewsDetailPage : ContentPage
    {
        NewsItem _news;
        public NewsItem News
        {
            get => _news;
            set
            {
                _news = value;
                LoadNews();
            }
        }

        public NewsDetailPage()
        {
            InitializeComponent();
        }

        void LoadNews()
        {
            LblTitle.Text = _news.Title;
            ImgNews.Source = _news.Thumbnail;
            // WebView yerine Label kullanýyoruz.
            LblDesc.Text = _news.Description;
        }

        private async void Share_Clicked(object sender, EventArgs e)
        {
            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Uri = _news.Link,
                Title = _news.Title
            });
        }
    }
}