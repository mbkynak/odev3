namespace odev3.Models
{
    public class CurrencyItem
    {
        public string Name { get; set; }
        public string Buying { get; set; }
        public string Selling { get; set; }
        public string ChangeRate { get; set; }
        public string Direction { get; set; } // Artış/Azalış oku için
        public Color DirectionColor { get; set; }
    }
}