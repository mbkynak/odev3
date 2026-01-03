namespace odev3.Models
{
    public class WeatherCity
    {
        public string Name { get; set; }
        
        public string ImageUrl => $"https://www.mgm.gov.tr/sunum/tahmin-klasik-5070.aspx?m={FormatName(Name)}&basla=1&bitir=5&rC=111&rZ=fff";

        
        private string FormatName(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            return name.ToUpper()
                .Replace("Ç", "C").Replace("Ğ", "G").Replace("İ", "I")
                .Replace("Ö", "O").Replace("Ş", "S").Replace("Ü", "U");
        }
    }
}