using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace TaskManagerAI
{
    public partial class Form1 : XtraForm
    {
        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _view = new();
        private readonly GorevService _servis = new();

        public Form1()
        {
            InitializeComponent();

            var panel = new PanelControl { Dock = DockStyle.Top, Height = 50 };
            var btnEkle = new SimpleButton { Text = "Yeni Görev", Location = new Point(10, 10), Size = new Size(110, 30) };
            var btnDuzenle = new SimpleButton { Text = "Düzenle", Location = new Point(130, 10), Size = new Size(110, 30) };
            var btnSil = new SimpleButton { Text = "Sil", Location = new Point(250, 10), Size = new Size(110, 30) };
            var btnAi = new SimpleButton { Text = "AI ile Alt Görev Üret", Location = new Point(370, 10), Size = new Size(170, 30) };
            btnAi.Click += async (s, e) => await AiAltGorevAsync(btnAi);
            var btnProje = new SimpleButton { Text = "Yeni Proje", Location = new Point(550, 10), Size = new Size(110, 30) };
            btnProje.Click += (s, e) => ProjeEkle();
            var btnGrafik = new SimpleButton { Text = "Grafik", Location = new Point(670, 10), Size = new Size(90, 30) };
            btnGrafik.Click += (s, e) => GrafikGoster();
            btnEkle.Click += (s, e) => GorevEkle();
            btnDuzenle.Click += (s, e) => GorevDuzenle();
            btnSil.Click += (s, e) => GorevSil();
            panel.Controls.AddRange(new Control[] { btnEkle, btnDuzenle, btnSil, btnAi, btnProje, btnGrafik });

            _grid.MainView = _view;
            _grid.ViewCollection.Add(_view);
            Controls.Add(_grid);
            Controls.Add(panel);
            _grid.BringToFront();

            Yukle();
        }

        private GridView Gorunum => _view;


        private void Yukle()
        {
            try
            {
                _grid.DataSource = _servis.Listele();
                Gorunum.PopulateColumns();
                foreach (var ad in new[] { "Id", "ProjeId", "KullaniciId", "OlusturmaTarihi" })
                    if (Gorunum.Columns[ad] != null) Gorunum.Columns[ad].Visible = false;
                Gorunum.OptionsBehavior.Editable = false;
                Gorunum.OptionsView.ColumnAutoWidth = true;
                Gorunum.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Veriler yüklenemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Gorev? Secili() => Gorunum.GetFocusedRow() as Gorev;

        private void GorevEkle()
        {
            var form = new GorevForm(new Gorev(), _servis.Projeler(), _servis.Kullanicilar());
            if (form.ShowDialog() != DialogResult.OK) return;
            try { _servis.Ekle(form.Gorev); Yukle(); }
            catch (Exception ex) { XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void GorevDuzenle()
        {
            var secili = Secili();
            if (secili == null) { XtraMessageBox.Show("Önce bir görev seçin."); return; }
            var form = new GorevForm(secili, _servis.Projeler(), _servis.Kullanicilar());
            if (form.ShowDialog() != DialogResult.OK) return;
            try { _servis.Guncelle(form.Gorev); Yukle(); }
            catch (Exception ex) { XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void GorevSil()
        {
            var secili = Secili();
            if (secili == null) { XtraMessageBox.Show("Önce bir görev seçin."); return; }
            if (XtraMessageBox.Show($"'{secili.Baslik}' silinsin mi?", "Onay",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { _servis.Sil(secili.Id); Yukle(); }
            catch (Exception ex) { XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void ProjeEkle()
        {
            var form = new ProjeForm();
            if (form.ShowDialog() != DialogResult.OK) return;
            try
            {
                new ProjeService().Ekle(form.Proje);
                XtraMessageBox.Show($"'{form.Proje.Ad}' projesi eklendi.", "Tamam");
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void GrafikGoster()
        {
            try
            {
                new GrafikForm(_servis.DurumDagilimi()).ShowDialog();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Grafik açılamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task AiAltGorevAsync(SimpleButton btn)
        {
            var secili = Secili();
            if (secili == null) { XtraMessageBox.Show("Önce alt görevlere bölünecek bir görev seçin."); return; }

            btn.Enabled = false;
            var eskiMetin = btn.Text;
            btn.Text = "Üretiliyor...";
            try
            {
                int adet = await _servis.AltGorevleriUretVeEkleAsync(secili, new GeminiAiService());
                Yukle();
                XtraMessageBox.Show($"{adet} alt görev yapay zeka ile eklendi.", "Tamam");
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Yapay zeka isteği başarısız: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btn.Text = eskiMetin;
                btn.Enabled = true;
            }
        }
    }
}