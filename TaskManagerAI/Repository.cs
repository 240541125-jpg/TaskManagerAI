using Microsoft.EntityFrameworkCore;

namespace TaskManagerAI
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext Db;

        public Repository(AppDbContext db) { Db = db; }

        public virtual List<T> Hepsi() => Db.Set<T>().ToList();

        public T? Bul(int id) => Db.Set<T>().Find(id);

        public void Ekle(T varlik)
        {
            Db.Set<T>().Add(varlik);
            Db.SaveChanges();
        }

        public void Guncelle(T varlik)
        {
            Db.Set<T>().Update(varlik);
            Db.SaveChanges();
        }

        public void Sil(int id)
        {
            var varlik = Bul(id);
            if (varlik == null) return;
            Db.Set<T>().Remove(varlik);
            Db.SaveChanges();
        }
    }

    public class GorevRepository : Repository<Gorev>
    {
        public GorevRepository(AppDbContext db) : base(db) { }

        public override List<Gorev> Hepsi() =>
            Db.Gorevler.Include(g => g.Proje).Include(g => g.Kullanici).ToList();
    }
}