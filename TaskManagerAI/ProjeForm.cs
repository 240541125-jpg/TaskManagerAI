using DevExpress.XtraEditors;

namespace TaskManagerAI
{
    public partial class ProjeForm : XtraForm
    {
        private readonly TextEdit txtAd = new();
        private readonly MemoEdit txtAciklama = new();
        private readonly DateEdit dtBaslangic = new();
        private readonly DateEdit dtBitis = new();

        public Proje Proje { get; } = new();

        public ProjeForm()
        {
            Text = "Yeni Proje";
            Size = new Size(420, 340);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            dtBaslangic.DateTime = DateTime.Today;
            dtBitis.DateTime = DateTime.Today.AddMonths(1);

            int y = 15;
            Ekle("Proje Adı", txtAd, ref y, 24);
            Ekle("Açıklama", txtAciklama, ref y, 70);
            Ekle("Başlangıç", dtBaslangic, ref y, 24);
            Ekle("Bitiş", dtBitis, ref y, 24);

            var btnKaydet = new SimpleButton { Text = "Kaydet", Location = new Point(210, y + 5), Size = new Size(85, 30) };
            var btnIptal = new SimpleButton { Text = "İptal", Location = new Point(305, y + 5), Size = new Size(85, 30) };
            btnKaydet.Click += Kaydet;
            btnIptal.Click += (s, e) => DialogResult = DialogResult.Cancel;
            Controls.Add(btnKaydet);
            Controls.Add(btnIptal);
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
            Proje.Ad = txtAd.Text.Trim();
            Proje.Aciklama = txtAciklama.Text;
            Proje.BaslangicTarihi = dtBaslangic.DateTime;
            Proje.BitisTarihi = dtBitis.DateTime;
            DialogResult = DialogResult.OK;
        }
    }
}