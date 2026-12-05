using System.Windows.Forms;
using Tyuiu.GilevaAP.Sprint6.Task4.V22.Lib;
namespace Tyuiu.GilevaAP.Sprint6.Task4.V22;

public partial class FormMain : Form
{
    public FormMain()
    {
        InitializeComponent();
    }
    DataService ds = new DataService();
    private void buttonDone_GAP_Click(object sender, EventArgs e)
    {
        try
        {
            int startStep = Convert.ToInt32(textBoxStartStep_GAP.Text);
            int stopStep = Convert.ToInt32(textBoxStopStep_GAP.Text);

            int len = ds.GetMassFunction(startStep, stopStep).Length;
            double[] valueArray = new double[len];
            valueArray = ds.GetMassFunction(startStep, stopStep);

            this.chartResult_GAP.ChartAreas[0].AxisX.Title = "Ось X";
            this.chartResult_GAP.ChartAreas[0].AxisY.Title = "Ось Y";
            this.chartResult_GAP.Series[0].Points.Clear();

            textBoxResult_GAP.Text = "";
            textBoxResult_GAP.AppendText("+----------+----------+" + Environment.NewLine);
            textBoxResult_GAP.AppendText("|    X     |   f(x)   |" + Environment.NewLine);
            textBoxResult_GAP.AppendText("+----------+----------+" + Environment.NewLine);
            this.chartResult_GAP.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            for (int i = 0; i <= len-1; i++)
            {
                this.chartResult_GAP.Series[0].Points.AddXY(startStep, valueArray[i]);
                textBoxResult_GAP.AppendText(String.Format("|{0,5:d}     |  {1,6:f2}  |", startStep, valueArray[i]) + Environment.NewLine);
                startStep++;
            }
            textBoxResult_GAP.AppendText("+----------+----------+" + Environment.NewLine);
        }
        catch
        {
            MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void buttonSave_GAP_Click(object sender, EventArgs e)
    {
        try
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V22.txt");
            File.WriteAllText(path, textBoxResult_GAP.Text);

            DialogResult dialogResult = MessageBox.Show(
                "Файл " + path + " сохранён успешно!\nОткрыть его в блокноте?",
                "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dialogResult == DialogResult.Yes)
            {
                System.Diagnostics.Process txt = new System.Diagnostics.Process();
                txt.StartInfo.FileName = "notepad.exe";
                txt.StartInfo.Arguments = path;
                txt.Start();
            }
        }
        catch
        {
            MessageBox.Show("Сбой при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
