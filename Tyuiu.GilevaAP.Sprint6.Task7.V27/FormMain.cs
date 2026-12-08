using Tyuiu.GilevaAP.Sprint6.Task7.V27.Lib;

namespace Tyuiu.GilevaAP.Sprint6.Task7.V27
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            openFileDialogTask_GAP.Filter = "Значения, разделенные запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogMatrix_GAP.Filter = "Значения, разделенные запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";

        }

        static int rows;
        static int columns;
        static string openFilePath;

        DataService ds = new DataService();

        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            columns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] lineValues = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(lineValues[c]);
                }
            }
            return arrayValues;
        }

        private void buttonOpenFile_GAP_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_GAP.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_GAP.FileName;
                int[,] arrayValues = LoadFromFileData(openFilePath);

                dataGridViewIn_GAP.ColumnCount = columns;
                dataGridViewIn_GAP.RowCount = rows;
                dataGridViewOut_GAP.ColumnCount = columns;
                dataGridViewOut_GAP.RowCount = rows;

                for (int i = 0; i < columns; i++)
                {
                    dataGridViewIn_GAP.Columns[i].Width = 35;
                    dataGridViewOut_GAP.Columns[i].Width = 35;
                }

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        dataGridViewIn_GAP.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                buttonDone_GAP.Enabled = true;
            }
        }

        private void buttonDone_GAP_Click(object sender, EventArgs e)
        {
            int[,] arrayValues = ds.GetMatrix(openFilePath);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewOut_GAP.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }

            buttonSaveFile_GAP.Enabled = true;
        }

        private void buttonSaveFile_GAP_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix_GAP.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix_GAP.InitialDirectory = Directory.GetCurrentDirectory();

            if (saveFileDialogMatrix_GAP.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialogMatrix_GAP.FileName;
                FileInfo fileInfo = new FileInfo(path);
                if (fileInfo.Exists)
                {
                    File.Delete(path);
                }

                string str = "";
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        if (j != columns - 1)
                        {
                            str += dataGridViewOut_GAP.Rows[i].Cells[j].Value + ";";
                        }
                        else
                        {
                            str += dataGridViewOut_GAP.Rows[i].Cells[j].Value;
                        }
                    }
                    File.AppendAllText(path, str + Environment.NewLine);
                    str = "";
                }
            }
        }

        private void buttonHelp_GAP_Click(Object sender, EventArgs e)
        {
            FormAbout_GAP formAbout = new FormAbout_GAP();
            formAbout.ShowDialog();
        }
    }
}
