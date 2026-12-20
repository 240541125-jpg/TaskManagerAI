namespace TaskManagerAI
{
    public class Gorev : BaseEntity
    {
        private string _baslik = "";

        public string Baslik
        {
            get => _baslik;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Görev başlığı boş olamaz.");
                _baslik = value.Trim();
            }
        }

        public string Aciklama { get; set; } = "";
        public string Oncelik { get; set; } = "Orta";
        public string Durum { get; set; } = "Yapılacak";
        public DateTime SonTarih { get; set; } = DateTime.Today.AddDays(7);

        public int ProjeId { get; set; }
        public Proje? Proje { get; set; }

        public int? KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }
        public int? UstGorevId { get; set; }
    }
}