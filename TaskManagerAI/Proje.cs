namespace TaskManagerAI
{
    public class Proje : BaseEntity
    {
        public string Ad { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public DateTime BaslangicTarihi { get; set; } = DateTime.Today;
        public DateTime? BitisTarihi { get; set; }

        public List<Gorev> Gorevler { get; set; } = new();

        public override string ToString() => Ad;
    }
}