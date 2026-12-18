using DevExpress.XtraCharts;
using DevExpress.XtraEditors;

namespace TaskManagerAI
{
    public partial class GrafikForm : XtraForm
    {
        public GrafikForm(Dictionary<string, int> veri)
        {
            Text = "Görev Durum Dağılımı";
            Size = new Size(600, 450);
            StartPosition = FormStartPosition.CenterParent;

            var chart = new ChartControl { Dock = DockStyle.Fill };
            var seri = new Series("Görevler", ViewType.Pie);

            foreach (var kv in veri)
                seri.Points.Add(new SeriesPoint(kv.Key, kv.Value));

            seri.Label.TextPattern = "{A}: {V}";
            chart.Series.Add(seri);
            chart.Titles.Add(new ChartTitle { Text = "Durumlara Göre Görevler" });
            chart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;

            Controls.Add(chart);
        }
    }
}