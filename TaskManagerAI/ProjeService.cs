namespace TaskManagerAI
{
    public class ProjeService
    {
        private readonly AppDbContext _db = new();
        private readonly IRepository<Proje> _repo;

        public ProjeService()
        {
            _db.Database.EnsureCreated();
            _repo = new Repository<Proje>(_db);
        }

        public List<Proje> Listele() => _repo.Hepsi();

        public void Ekle(Proje proje)
        {
            Dogrula(proje);
            _repo.Ekle(proje);
        }

        private static void Dogrula(Proje p)
        {
            if (string.IsNullOrWhiteSpace(p.Ad))
                throw new ArgumentException("Proje adı boş olamaz.");
            if (p.BitisTarihi.HasValue && p.BitisTarihi < p.BaslangicTarihi)
                throw new ArgumentException("Bitiş tarihi başlangıçtan önce olamaz.");
        }
    }
}