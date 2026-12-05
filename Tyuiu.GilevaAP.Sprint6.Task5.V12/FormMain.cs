using System.Diagnostics;
using Tyuiu.GilevaAP.Sprint6.Task5.V12.Lib;
namespace Tyuiu.GilevaAP.Sprint6.Task5.V12
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        string path = Path.Combine(@"C:/", "DataSprint6", "InputDataFileTask5V12.txt");

        private void buttonDone_GAP_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewResult_GAP.ColumnCount = 2;
                dataGridViewResult_GAP.Columns[0].AutoSizeMode =DataGridViewAutoSizeColumnMode.None;
                dataGridViewResult_GAP.Columns[0].Width = 70;
                dataGridViewResult_GAP.Columns[1].AutoSizeMode =DataGridViewAutoSizeColumnMode.Fill;
                dataGridViewResult_GAP.Rows.Clear();

                chartResult_GAP.ChartAreas[0].AxisX.Title = "Ось X";
                chartResult_GAP.ChartAreas[0].AxisY.Title = "Ось Y";
                chartResult_GAP.Series[0].Points.Clear();

                double[] numsMass = ds.LoadFromDataFile(path);

                for (int i = 0; i < numsMass.Length; i++)
                {
                    dataGridViewResult_GAP.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                    chartResult_GAP.Series[0].Points.AddXY(i + 1, numsMass[i]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void buttonOpen_GAP_Click(object sender, EventArgs e)
        {
            Process txt = new Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }
        private void buttonHelp_GAP_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнила студентка группы СМАРТб-26-1 Гилёва Анна Петровна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}