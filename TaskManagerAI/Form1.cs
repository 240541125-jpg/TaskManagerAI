using DevExpress.XtraEditors;
using DevExpress.XtraGrid;

namespace TaskManagerAI
{
    public partial class Form1 : XtraForm
    {
        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };

        public Form1()
        {
            InitializeComponent();
            Controls.Add(_grid);
            GorevleriYukle();
        }

        private void GorevleriYukle()
        {
            try
            {
                var servis = new GorevService();
                _grid.DataSource = servis.Listele();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Veriler yüklenemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
