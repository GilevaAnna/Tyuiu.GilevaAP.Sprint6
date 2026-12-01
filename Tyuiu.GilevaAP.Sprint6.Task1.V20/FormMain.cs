using Tyuiu.GilevaAP.Sprint6.Task1.V20.Lib;
namespace Tyuiu.GilevaAP.Sprint6.Task1.V20
{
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

                string strLine;
                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray;
                valueArray = new double[len];
                valueArray = ds.GetMassFunction(startStep, stopStep);
                textBoxResult_GAP.Text = "";
                textBoxResult_GAP.AppendText("+----------+----------+" + Environment.NewLine);
                textBoxResult_GAP.AppendText("|    X     |   f(x)   |" + Environment.NewLine);
                textBoxResult_GAP.AppendText("+----------+----------+" + Environment.NewLine);

                for (int i = 0; i <= len - 1; i++)
                {
                    strLine = String.Format("|{0,5:d}     |  {1, 6:f2}  |", startStep, valueArray[i]);
                    textBoxResult_GAP.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }
                textBoxResult_GAP.AppendText("+----------+----------+" + Environment.NewLine);
            }
            catch 
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
        private void buttonHelp_GAP_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнила студентка группы СМАРТб-26-1 Гилёва Анна Петровна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
