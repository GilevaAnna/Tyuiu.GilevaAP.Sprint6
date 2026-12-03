using Tyuiu.GilevaAP.Sprint6.Task3.V2.Lib;
namespace Tyuiu.GilevaAP.Sprint6.Task3.V2
{
    public partial class FormMain_GAP : Form
    {
        public FormMain_GAP()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        int[,] matrix = new int[5, 5]
            {
                { -12, -4, -20, 5, -5},
                { 2, 15, 1, -20, 7},
                { 15, -15, 2, 11, 5},
                { -19, -9, 16, 0, 1},
                { 17, 16, 5, 12, -8},
            };
        
        private void buttonDone_GAP_Click(object sender, EventArgs e)
        {
            try
            {
                int[,] res = ds.Calculate(matrix);
                int rows = res.GetLength(0);
                int cols = res.GetLength(1);
                dataGridViewIn_GAP.ColumnCount = cols;
                dataGridViewIn_GAP.RowCount = rows;

                dataGridViewIn_GAP.AllowUserToAddRows = false;
                dataGridViewIn_GAP.RowHeadersVisible = false;
                dataGridViewIn_GAP.ColumnHeadersVisible = false;
                dataGridViewIn_GAP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        dataGridViewIn_GAP.Columns[i].Width = 40;
                        dataGridViewIn_GAP.Rows[i].Cells[j].Value = res[i, j];
                    }
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void buttonHelp_GAP_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнила студентка группы СМАРТб-26-1 Гилёва Анна Петровна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
