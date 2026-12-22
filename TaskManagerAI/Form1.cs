using System.Diagnostics;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraTreeList;

namespace TaskManagerAI
{
    public partial class Form1 : XtraForm
    {
        private readonly TreeList _tree = new();
        private readonly GorevService _servis = new();

        private static readonly Color Kenar = Color.FromArgb(24, 27, 46);
        private static readonly Color KenarUzeri = Color.FromArgb(44, 49, 80);
        private static readonly Color Vurgu = Color.FromArgb(99, 102, 241);
        private static readonly Color Zemin = Color.FromArgb(243, 245, 250);

        private readonly Label _lblToplam = new();
        private readonly Label _lblYapilacak = new();
        private readonly Label _lblDevam = new();
        private readonly Label _lblBitti = new();

        public Form1()
        {
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.Office2019Colorful);
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10.5f);

            InitializeComponent();

            Text = "Yapay Zeka Destekli Proje ve Görev Takip Sistemi";
            Size = new Size(1280, 720);
            MinimumSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Zemin;

            // ---------- Sol kenar menü ----------
            var menu = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 240,
                BackColor = Kenar,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 0, 0, 0)
            };
            menu.Controls.Add(new Label
            {
                Text = "TaskFlow AI",
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 18f),
                Size = new Size(240, 70),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(22, 0, 0, 0),
                Margin = new Padding(0)
            });
            menu.Controls.Add(MenuEtiket("GÖREVLER"));
            menu.Controls.Add(MenuButon("Yeni Görev", Kenar, (s, e) => GorevEkle()));
            menu.Controls.Add(MenuButon("Düzenle", Kenar, (s, e) => GorevDuzenle()));
            menu.Controls.Add(MenuButon("Sil", Kenar, (s, e) => GorevSil()));
            menu.Controls.Add(MenuEtiket("YAPAY ZEKA"));
            var btnAi = MenuButon("AI ile Alt Görev Üret", Vurgu, null);
            btnAi.Click += async (s, e) => await AiAltGorevAsync(btnAi);
            menu.Controls.Add(btnAi);
            menu.Controls.Add(MenuEtiket("PROJE VE RAPOR"));
            menu.Controls.Add(MenuButon("Yeni Proje", Kenar, (s, e) => ProjeEkle()));
            menu.Controls.Add(MenuButon("Durum Grafiği", Kenar, (s, e) => GrafikGoster()));
            menu.Controls.Add(MenuButon("PDF Aktar", Kenar, (s, e) => PdfAktar()));

            // ---------- Sağ içerik ----------
            var baslik = new Panel { Dock = DockStyle.Fill, BackColor = Zemin, Padding = new Padding(28, 14, 0, 0) };
            baslik.Controls.Add(new Label
            {
                Text = "Görevlerim",
                Font = new Font("Segoe UI Semibold", 22f),
                ForeColor = Color.FromArgb(30, 35, 60),
                AutoSize = true,
                Location = new Point(26, 8)
            });
            baslik.Controls.Add(new Label
            {
                Text = DateTime.Now.ToString("dd MMMM yyyy, dddd", new System.Globalization.CultureInfo("tr-TR"))
                       + "   •   Şevval Bulut",
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Color.FromArgb(120, 126, 150),
                AutoSize = true,
                Location = new Point(30, 54)
            });

            var kartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(20, 4, 20, 8),
                BackColor = Zemin
            };
            for (int i = 0; i < 4; i++) kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            kartlar.Controls.Add(Kart("Toplam Görev", Vurgu, _lblToplam), 0, 0);
            kartlar.Controls.Add(Kart("Yapılacak", Color.FromArgb(225, 70, 70), _lblYapilacak), 1, 0);
            kartlar.Controls.Add(Kart("Devam Ediyor", Color.FromArgb(235, 160, 20), _lblDevam), 2, 0);
            kartlar.Controls.Add(Kart("Tamamlandı", Color.FromArgb(40, 170, 90), _lblBitti), 3, 0);

            _tree.Dock = DockStyle.Fill;
            _tree.KeyFieldName = "Id";
            _tree.ParentFieldName = "UstGorevId";
            _tree.NodeCellStyle += HucreRengi;
            _tree.OptionsFind.AlwaysVisible = true;
            _tree.OptionsFind.FindNullPrompt = "Görev ara...";
            _tree.OptionsFind.ShowCloseButton = false;
      
            _tree.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 10.5f);
            _tree.Appearance.HeaderPanel.ForeColor = Color.FromArgb(70, 76, 110);
            _tree.Appearance.HeaderPanel.BackColor = Color.FromArgb(232, 235, 247);
            _tree.Appearance.HeaderPanel.Options.UseFont = true;
            _tree.Appearance.HeaderPanel.Options.UseForeColor = true;
            _tree.Appearance.HeaderPanel.Options.UseBackColor = true;
            _tree.Appearance.Row.Font = new Font("Segoe UI", 11f);
            _tree.Appearance.Row.Options.UseFont = true;
            _tree.OptionsView.EnableAppearanceEvenRow = true;
            _tree.Appearance.EvenRow.BackColor = Color.FromArgb(247, 248, 253);
            _tree.Appearance.EvenRow.Options.UseBackColor = true;

            var listeKap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 0, 28, 24), BackColor = Zemin };
            listeKap.Controls.Add(_tree);

            var sag = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Zemin,
                Margin = new Padding(0)
            };
            sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
            sag.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sag.Controls.Add(baslik, 0, 0);
            sag.Controls.Add(kartlar, 0, 1);
            sag.Controls.Add(listeKap, 0, 2);

            Controls.Add(sag);
            Controls.Add(menu);

            Yukle();
        }

        private static Control MenuEtiket(string metin) => new Label
        {
            Text = metin,
            ForeColor = Color.FromArgb(120, 128, 175),
            Font = new Font("Segoe UI Semibold", 8.5f),
            Size = new Size(240, 38),
            TextAlign = ContentAlignment.BottomLeft,
            Padding = new Padding(24, 0, 0, 6),
            Margin = new Padding(0)
        };

        private static SimpleButton MenuButon(string metin, Color zemin, EventHandler? tiklama)
        {
            var b = new SimpleButton
            {
                Text = "      " + metin,
                Size = new Size(240, 46),
                Margin = new Padding(0),
                Cursor = Cursors.Hand,
                ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            b.LookAndFeel.UseDefaultLookAndFeel = false;
            b.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            b.Appearance.BackColor = zemin;
            b.Appearance.ForeColor = Color.White;
            b.Appearance.Font = new Font("Segoe UI Semibold", 10.5f);
            b.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            b.Appearance.Options.UseBackColor = true;
            b.Appearance.Options.UseForeColor = true;
            b.Appearance.Options.UseFont = true;
            b.AppearanceHovered.BackColor = zemin == Kenar ? KenarUzeri : Color.FromArgb(120, 122, 248);
            b.AppearanceHovered.ForeColor = Color.White;
            b.AppearanceHovered.Options.UseBackColor = true;
            b.AppearanceHovered.Options.UseForeColor = true;
            b.AppearancePressed.BackColor = KenarUzeri;
            b.AppearancePressed.Options.UseBackColor = true;
            if (tiklama != null) b.Click += tiklama;
            return b;
        }

        private static Control Kart(string baslik, Color renk, Label sayi)
        {
            var kart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(8, 4, 8, 4) };
            kart.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 6, BackColor = renk });
            sayi.Text = "0";
            sayi.Font = new Font("Segoe UI Semibold", 26f);
            sayi.ForeColor = renk;
            sayi.AutoSize = true;
            sayi.Location = new Point(24, 34);
            kart.Controls.Add(sayi);
            kart.Controls.Add(new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Color.FromArgb(110, 116, 140),
                AutoSize = true,
                Location = new Point(26, 12)
            });
            return kart;
        }

        private void KartlariGuncelle(System.Collections.IEnumerable liste)
        {
            var gorevler = liste.Cast<Gorev>().ToList();
            _lblToplam.Text = gorevler.Count.ToString();
            _lblYapilacak.Text = gorevler.Count(g => g.Durum == "Yapılacak").ToString();
            _lblDevam.Text = gorevler.Count(g => g.Durum == "Devam ediyor").ToString();
            _lblBitti.Text = gorevler.Count(g => g.Durum == "Tamamlandı").ToString();
        }

        private void HucreRengi(object? sender, DevExpress.XtraTreeList.GetCustomNodeCellStyleEventArgs e)
        {
            if (e.Column.FieldName != "Durum") return;
            if (_tree.GetDataRecordByNode(e.Node) is not Gorev g) return;

            if (g.Durum == "Tamamlandı")
            {
                e.Appearance.ForeColor = Color.FromArgb(30, 150, 60);
                e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
            }
            else if (g.Durum == "Yapılacak")
            {
                e.Appearance.ForeColor = Color.FromArgb(200, 40, 40);
                e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
            }
            else if (g.Durum == "Devam ediyor")
            {
                e.Appearance.ForeColor = Color.FromArgb(205, 130, 0);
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

            Baslik("Baslik", "Başlık", 0, 270);
            Baslik("Aciklama", "Açıklama", 1, 150);
            Baslik("Oncelik", "Öncelik", 2, 85);
            Baslik("Durum", "Durum", 3, 135);
            Baslik("SonTarih", "Son Tarih", 4, 120);
            Baslik("Proje", "Proje", 5, 115);
            Baslik("Kullanici", "Atanan Kişi", 6, 125);

            _tree.OptionsBehavior.Editable = false;
            _tree.OptionsView.ShowIndicator = false;
            _tree.RowHeight = 34;
        }

        private void Yukle()
        {
            try
            {
                var liste = _servis.Listele();
                _tree.DataSource = liste;
                KartlariGuncelle((System.Collections.IEnumerable)liste);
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