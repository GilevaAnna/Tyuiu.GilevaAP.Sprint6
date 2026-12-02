using Tyuiu.GilevaAP.Sprint6.Task2.V16.Lib;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
namespace Tyuiu.GilevaAP.Sprint6.Task2.V16
{
    public partial class FormMain : Form
    {
        Chart chartFunction_GAP = new Chart();
        DataService ds = new DataService();
        public FormMain()
        {
            InitializeComponent();
            SetupChart();
        }
        private void SetupChart()
        {
            chartFunction_GAP.Parent = panelChart_GAP;
            chartFunction_GAP.Dock = DockStyle.Fill;

            ChartArea area = new ChartArea("MainArea");
            chartFunction_GAP.ChartAreas.Add(area);

            Series series = new Series("Series1");
            series.ChartType = SeriesChartType.Spline;
            series.BorderWidth = 2;
            chartFunction_GAP.Series.Add(series);
        }
        

        private void buttonDone_GAP_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_GAP.Text);
                int stopStep = Convert.ToInt32(textBoxStop_GAP.Text);
                
                double[] valueArray = ds.GetMassFunction(startStep, stopStep);
                int len = valueArray.Length;

                this.chartFunction_GAP.Titles.Clear();
                this.chartFunction_GAP.Titles.Add("График функции F(x)");

                this.chartFunction_GAP.ChartAreas[0].AxisX.Title = "Ось Х";
                this.chartFunction_GAP.ChartAreas[0].AxisY.Title = "Ось Y";

                this.dataGridViewFunction_GAP.Rows.Clear();
                this.chartFunction_GAP.Series[0].Points.Clear();

                for (int i = 0; i < len; i++)
                {
                    this.dataGridViewFunction_GAP.Rows.Add(Convert.ToString(startStep), Convert.ToString(valueArray[i]));
                    this.chartFunction_GAP.Series[0].Points.AddXY(startStep, valueArray[i]);
                    startStep++;
                }
            }
            catch 
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        private void buttonHelp_GAP_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнила студентка группы СМАРТб-26-1 Гилёва Анна Петровна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
