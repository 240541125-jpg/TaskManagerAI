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