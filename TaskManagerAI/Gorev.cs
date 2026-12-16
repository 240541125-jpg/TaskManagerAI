namespace TaskManagerAI
{
    public class Gorev
    {
        public int Id { get; set; }
        public string Baslik { get; set; } = "";
        public string Oncelik { get; set; } = "Orta";
        public string Durum { get; set; } = "Yapılacak";
        public DateTime SonTarih { get; set; }
    }
}