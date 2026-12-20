using System.Diagnostics;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraTreeList;

namespace TaskManagerAI
{
    public partial class Form1 : XtraForm
    {
        private readonly TreeList _tree = new() { Dock = DockStyle.Fill };
        private readonly GorevService _servis = new();

        public Form1()
        {
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.Office2019Black);
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10.5f);

            InitializeComponent();

            Text = "Yapay Zeka Destekli Proje ve Görev Takip Sistemi";
            Size = new Size(1200, 650);
            StartPosition = FormStartPosition.CenterScreen;

            var panel = new PanelControl { Dock = DockStyle.Top, Height = 60 };
            var akis = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 10, 10, 5),
                WrapContents = false
            };

            akis.Controls.Add(Buton("Yeni Görev", (s, e) => GorevEkle()));
            akis.Controls.Add(Buton("Düzenle", (s, e) => GorevDuzenle()));
            akis.Controls.Add(Buton("Sil", (s, e) => GorevSil()));
            akis.Controls.Add(Ayirac());
            var btnAi = Buton("AI ile Alt Görev Üret", null, 190);
            btnAi.Click += async (s, e) => await AiAltGorevAsync(btnAi);
            akis.Controls.Add(btnAi);
            akis.Controls.Add(Ayirac());
            akis.Controls.Add(Buton("Yeni Proje", (s, e) => ProjeEkle()));
            akis.Controls.Add(Buton("Grafik", (s, e) => GrafikGoster()));
            akis.Controls.Add(Buton("PDF Aktar", (s, e) => PdfAktar()));
            panel.Controls.Add(akis);

            _tree.KeyFieldName = "Id";
            _tree.ParentFieldName = "UstGorevId";
            _tree.NodeCellStyle += HucreRengi;
            _tree.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 11f);
            _tree.Appearance.HeaderPanel.ForeColor = Color.FromArgb(255, 193, 7);
            _tree.Appearance.Row.Font = new Font("Segoe UI", 11f);

            Controls.Add(_tree);
            Controls.Add(panel);
            _tree.BringToFront();

            Yukle();
        }

        private static SimpleButton Buton(string metin, EventHandler? tiklama, int genislik = 120)
        {
            var b = new SimpleButton
            {
                Text = metin,
                Size = new Size(genislik, 36),
                Margin = new Padding(0, 0, 8, 0),
                Font = new Font("Segoe UI Semibold", 10f)
            };
            if (tiklama != null) b.Click += tiklama;
            return b;
        }

        private static Control Ayirac() => new Panel { Size = new Size(12, 36), Margin = new Padding(0) };

        private void HucreRengi(object? sender, DevExpress.XtraTreeList.GetCustomNodeCellStyleEventArgs e)
        {
            if (e.Column.FieldName != "Durum") return;
            if (_tree.GetDataRecordByNode(e.Node) is not Gorev g) return;

            if (g.Durum == "Tamamlandı")
            {
                e.Appearance.ForeColor = Color.FromArgb(76, 217, 100);
                e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
            }
            else if (g.Durum == "Yapılacak")
            {
                e.Appearance.ForeColor = Color.FromArgb(255, 82, 82);
                e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
            }
            else if (g.Durum == "Devam ediyor")
            {
                e.Appearance.ForeColor = Color.FromArgb(255, 193, 7);
                e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
            }
        }

        private void Bicimlendir()
        {
            foreach (var ad in new[] { "Id", "ProjeId", "KullaniciId", "UstGorevId", "OlusturmaTarihi" })
                if (_tree.Columns[ad] != null) _tree.Columns[ad].Visible = false;

            void Baslik(string alan, string baslik, int sira, int genislik)
            {
                var c = _tree.Columns[alan];
                if (c == null) return;
                c.Caption = baslik;
                c.VisibleIndex = sira;
                c.Width = genislik;
            }

            Baslik("Baslik", "Başlık", 0, 330);
            Baslik("Aciklama", "Açıklama", 1, 200);
            Baslik("Oncelik", "Öncelik", 2, 90);
            Baslik("Durum", "Durum", 3, 120);
            Baslik("SonTarih", "Son Tarih", 4, 110);
            Baslik("Proje", "Proje", 5, 130);
            Baslik("Kullanici", "Atanan Kişi", 6, 130);

            _tree.OptionsBehavior.Editable = false;
            _tree.OptionsView.ShowIndicator = false;
            _tree.RowHeight = 30;
        }

        private void Yukle()
        {
            try
            {
                _tree.DataSource = _servis.Listele();
                _tree.PopulateColumns();
                Bicimlendir();
                _tree.ExpandAll();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Veriler yüklenemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Gorev? Secili() =>
            _tree.FocusedNode == null ? null : _tree.GetDataRecordByNode(_tree.FocusedNode) as Gorev;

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
            if (XtraMessageBox.Show($"'{secili.Baslik}' ve alt görevleri silinsin mi?", "Onay",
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
            try { new GrafikForm(_servis.DurumDagilimi()).ShowDialog(); }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Grafik açılamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PdfAktar()
        {
            using var dlg = new SaveFileDialog { Filter = "PDF|*.pdf", FileName = "GorevRaporu.pdf" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                _tree.ExportToPdf(dlg.FileName);
                Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("PDF oluşturulamadı: " + ex.Message, "Hata",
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