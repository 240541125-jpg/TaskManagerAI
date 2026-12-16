using DevExpress.XtraEditors;

namespace TaskManagerAI
{
    public partial class Form1 : XtraForm
    {
        public Form1()
        {
            InitializeComponent();
            GorevleriYukle();
        }

        private void GorevleriYukle()
        {
            var gorevler = new List<Gorev>
    {
        new Gorev { Id = 1, Baslik = "Veritabanı tasarla", Oncelik = "Yüksek", Durum = "Devam ediyor", SonTarih = DateTime.Today.AddDays(3) },
        new Gorev { Id = 2, Baslik = "Ana formu hazırla", Oncelik = "Orta", Durum = "Yapılacak", SonTarih = DateTime.Today.AddDays(7) },
        new Gorev { Id = 3, Baslik = "Yapay zeka servisini ekle", Oncelik = "Yüksek", Durum = "Yapılacak", SonTarih = DateTime.Today.AddDays(14) }
    };

            var grid = new DevExpress.XtraGrid.GridControl();
            grid.Dock = DockStyle.Fill;
            grid.DataSource = gorevler;
            Controls.Add(grid);
        }

        
        }
    }
