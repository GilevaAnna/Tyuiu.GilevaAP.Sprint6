using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GilevaAP.Sprint6.Task7.V27.Lib
{
    public class DataService : ISprint6Task7V27
    {
        public int[,] GetMatrix(string path)
        {
            string fileData = File.ReadAllText(path);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            int rows = lines.Length;
            int cols = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                string[] lineValues = lines[i].Split(';');
                for (int j = 0; j < cols; j++)
                {
                    arrayValues[i, j] = Convert.ToInt32(lineValues[j]);
                }
            }
            for (int j = 0; j< cols; j++)
            {
                if (arrayValues[4, j] < 0)
                {
                    arrayValues[4, j] = -1;
                }
            }
            return arrayValues;

        }
    }
}
