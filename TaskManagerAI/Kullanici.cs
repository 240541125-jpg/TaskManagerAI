namespace TaskManagerAI
{
    public class Kullanici : BaseEntity
    {
        public string AdSoyad { get; set; } = "";
        public string Eposta { get; set; } = "";

        public List<Gorev> Gorevler { get; set; } = new();

        public override string ToString() => AdSoyad;
    }
}