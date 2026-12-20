namespace TaskManagerAI
{
    public class GorevService
    {
        private readonly AppDbContext _db = new();
        private readonly IRepository<Gorev> _repo;

        public GorevService()
        {
            _db.Database.EnsureCreated();
            _repo = new GorevRepository(_db);
            OrnekVeriEkle();
        }

        public List<Gorev> Listele() => _repo.Hepsi();
        public List<Proje> Projeler() => _db.Projeler.ToList();
        public List<Kullanici> Kullanicilar() => _db.Kullanicilar.ToList();

        public void Ekle(Gorev gorev)
        {
            Dogrula(gorev);
            _repo.Ekle(gorev);
        }

        public void Guncelle(Gorev gorev)
        {
            Dogrula(gorev);
            _repo.Guncelle(gorev);
        }
        public void Sil(int id)
        {
            var altlar = _db.Gorevler.Where(g => g.UstGorevId == id).Select(g => g.Id).ToList();
            foreach (var a in altlar) Sil(a);
            _repo.Sil(id);
        }

        public Dictionary<string, int> DurumDagilimi() =>
    _repo.Hepsi()
         .GroupBy(g => g.Durum)
         .ToDictionary(g => g.Key, g => g.Count());
        private static void Dogrula(Gorev g)
        {
            if (string.IsNullOrWhiteSpace(g.Baslik))
                throw new ArgumentException("Görev başlığı boş olamaz.");
            if (g.ProjeId <= 0)
                throw new ArgumentException("Bir proje seçmelisiniz.");
        }

        public async Task<int> AltGorevleriUretVeEkleAsync(Gorev anaGorev, IAiService ai)
        {
            var basliklar = await ai.AltGorevUretAsync(anaGorev.Baslik, anaGorev.Aciklama);
            foreach (var b in basliklar)
            {
                _repo.Ekle(new Gorev
                {
                    Baslik = b,
                    UstGorevId = anaGorev.Id,
                    Aciklama = $"'{anaGorev.Baslik}' görevinin alt görevi (yapay zeka önerisi)",
                    Oncelik = anaGorev.Oncelik,
                    Durum = "Yapılacak",
                    SonTarih = anaGorev.SonTarih,
                    ProjeId = anaGorev.ProjeId,
                    KullaniciId = anaGorev.KullaniciId
                });
            }
            return basliklar.Count;
        }

        private void OrnekVeriEkle()
        {
            if (_db.Projeler.Any()) return;

            var kullanici = new Kullanici { AdSoyad = "Şevval Bulut", Eposta = "240541125@firat.edu.tr" };
            var proje = new Proje { Ad = "Dönem Projesi", Aciklama = "NTP dönem projesi" };
            _db.Kullanicilar.Add(kullanici);
            _db.Projeler.Add(proje);
            _db.SaveChanges();

            _repo.Ekle(new Gorev { Baslik = "Veritabanı tasarla", Oncelik = "Yüksek", Durum = "Devam ediyor", ProjeId = proje.Id, KullaniciId = kullanici.Id });
            _repo.Ekle(new Gorev { Baslik = "Ana formu hazırla", Oncelik = "Orta", ProjeId = proje.Id, KullaniciId = kullanici.Id });
            _repo.Ekle(new Gorev { Baslik = "Yapay zeka servisini ekle", Oncelik = "Yüksek", ProjeId = proje.Id, KullaniciId = kullanici.Id });
        }
    }
}