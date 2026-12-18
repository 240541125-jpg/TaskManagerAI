namespace TaskManagerAI
{
    public interface IRepository<T> where T : BaseEntity
    {
        List<T> Hepsi();
        T? Bul(int id);
        void Ekle(T varlik);
        void Guncelle(T varlik);
        void Sil(int id);
    }
}