using DevExpress.XtraEditors;

namespace TaskManagerAI
{
    public partial class GorevForm : XtraForm
    {
        private readonly TextEdit txtBaslik = new();
        private readonly MemoEdit txtAciklama = new();
        private readonly ComboBoxEdit cmbOncelik = new();
        private readonly ComboBoxEdit cmbDurum = new();
        private readonly DateEdit dtSonTarih = new();
        private readonly LookUpEdit lkProje = new();
        private readonly LookUpEdit lkKullanici = new();

        public Gorev Gorev { get; }

        public GorevForm(Gorev gorev, List<Proje> projeler, List<Kullanici> kullanicilar)
        {
            Gorev = gorev;
            Text = gorev.Id == 0 ? "Yeni Görev" : "Görevi Düzenle";
            Size = new Size(420, 470);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            cmbOncelik.Properties.Items.AddRange(new[] { "Düşük", "Orta", "Yüksek" });
            cmbDurum.Properties.Items.AddRange(new[] { "Yapılacak", "Devam ediyor", "Tamamlandı" });

            lkProje.Properties.DataSource = projeler;
            lkProje.Properties.DisplayMember = "Ad";
            lkProje.Properties.ValueMember = "Id";
            lkProje.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad"));
            lkProje.Properties.ShowHeader = false;

            lkKullanici.Properties.DataSource = kullanicilar;
            lkKullanici.Properties.DisplayMember = "AdSoyad";
            lkKullanici.Properties.ValueMember = "Id";
            lkKullanici.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("AdSoyad"));
            lkKullanici.Properties.ShowHeader = false;
            lkKullanici.Properties.NullText = "";
            lkProje.Properties.NullText = "";

            int y = 15;
            Ekle("Başlık", txtBaslik, ref y, 24);
            Ekle("Açıklama", txtAciklama, ref y, 70);
            Ekle("Öncelik", cmbOncelik, ref y, 24);
            Ekle("Durum", cmbDurum, ref y, 24);
            Ekle("Son Tarih", dtSonTarih, ref y, 24);
            Ekle("Proje", lkProje, ref y, 24);
            Ekle("Atanan Kişi", lkKullanici, ref y, 24);

            var btnKaydet = new SimpleButton { Text = "Kaydet", Location = new Point(210, y + 5), Size = new Size(85, 30) };
            var btnIptal = new SimpleButton { Text = "İptal", Location = new Point(305, y + 5), Size = new Size(85, 30) };
            btnKaydet.Click += Kaydet;
            btnIptal.Click += (s, e) => DialogResult = DialogResult.Cancel;
            Controls.Add(btnKaydet);
            Controls.Add(btnIptal);

            txtBaslik.Text = gorev.Baslik;
            txtAciklama.Text = gorev.Aciklama;
            cmbOncelik.Text = gorev.Oncelik;
            cmbDurum.Text = gorev.Durum;
            dtSonTarih.DateTime = gorev.SonTarih;
            if (gorev.ProjeId > 0) lkProje.EditValue = gorev.ProjeId;
            if (gorev.KullaniciId.HasValue) lkKullanici.EditValue = gorev.KullaniciId.Value;
        }

        private void Ekle(string etiket, Control kontrol, ref int y, int yukseklik)
        {
            Controls.Add(new LabelControl { Text = etiket, Location = new Point(15, y + 4) });
            kontrol.Location = new Point(110, y);
            kontrol.Size = new Size(280, yukseklik);
            Controls.Add(kontrol);
            y += yukseklik + 14;
        }

        private void Kaydet(object? sender, EventArgs e)
        {
            try
            {
                Gorev.Baslik = txtBaslik.Text;
                Gorev.Aciklama = txtAciklama.Text;
                Gorev.Oncelik = cmbOncelik.Text;
                Gorev.Durum = cmbDurum.Text;
                Gorev.SonTarih = dtSonTarih.DateTime;
                Gorev.ProjeId = lkProje.EditValue is int p ? p : 0;
                Gorev.KullaniciId = lkKullanici.EditValue is int k ? k : null;
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}