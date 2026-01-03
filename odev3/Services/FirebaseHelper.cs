using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Database;
using Firebase.Database.Query;
using odev3.Models;
using Newtonsoft.Json;

namespace odev3
{
    public static class FirebaseHelper
    {
       
        public static string ApiKey = "AIzaSyCqzNt8qHcchc6m54cSTUOqEoVS1AqLpdY";

        //Buraya kendi firebase url mi giriyorum.
        public static string BaseUrl = "https://odev3-d5cbc-default-rtdb.firebaseio.com/";

        public static FirebaseAuthClient AuthClient;
        public static FirebaseClient DbClient;
        public static UserCredential UserUserCredential;

        public static void Initialize()
        {
            var config = new FirebaseAuthConfig
            {
                ApiKey = ApiKey,
                AuthDomain = "odev3-d5cbc.firebaseapp.com",
                Providers = new FirebaseAuthProvider[] { new EmailProvider() }
            };
            AuthClient = new FirebaseAuthClient(config);
            DbClient = new FirebaseClient(BaseUrl);
        }

        
        public static async Task<List<CurrencyItem>> GetCurrenciesAsync()
        {
            var list = new List<CurrencyItem>();

            
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

            using (var client = new HttpClient(handler))
            {
                try
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

                    var json = await client.GetStringAsync("https://finans.truncgil.com/today.json");

                    dynamic data = JsonConvert.DeserializeObject(json);

                    var targets = new Dictionary<string, string>
                    // Burada kur degerlerini ve isimlerini belirtiyorum.
            {
                { "USD", "Dolar" },
                { "EUR", "Euro" },
                { "GBP", "Sterlin" },          
                { "gram-altin", "Gram Altın" }, 
                { "ceyrek-altin", "Çeyrek Altın"}, 
                { "gumus", "Gümüş" },           
                { "BTC", "BTC (USD)" },         
                { "ETH", "ETH (USD)" },        
                { "bist-100", "BIST 100" }      
            };

                    foreach (var target in targets)
                    {
                        try
                        {
                            // API'den ilgili birimi buluyorum.
                            var apiCode = target.Key;
                            var displayName = target.Value;
                            var item = data[apiCode];

                            // Eğer veri varsa listeye ekliyor.
                            if (item != null)
                            {
                              
                                string alis = item["Alış"].ToString();
                                string satis = item["Satış"].ToString();
                                string degisim = item["Değişim"].ToString();

                                bool isUp = !degisim.Contains("-");

                                list.Add(new CurrencyItem
                                {
                                    Name = displayName,
                                    Buying = alis,
                                    Selling = satis,
                                    ChangeRate = degisim,
                                    Direction = isUp ? "↑" : "↓",
                                    DirectionColor = isUp ? Colors.Green : Colors.Red
                                });
                            }
                        }
                        catch
                        {
                            // Tek bir birim hata verirse diğerlerini etkilemesin diye boş geçiyoruz
                            continue;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Genel bir bağlantı hatası olursa konsola yaz (Uygulama çökmesin)
                    System.Diagnostics.Debug.WriteLine("API Hatası: " + ex.Message);
                }
            }

            return list;
        }
    }
}