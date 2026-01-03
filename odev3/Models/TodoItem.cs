namespace odev3.Models
{
    public class TodoItem
    {
        public string Key { get; set; } 
        public string Baslik { get; set; }
        public string Detay { get; set; }
        public string Tarih { get; set; }
        public string Saat { get; set; }
        public bool YapildiMi { get; set; }
    }
}