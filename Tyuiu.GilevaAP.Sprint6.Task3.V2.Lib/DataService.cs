using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GilevaAP.Sprint6.Task3.V2.Lib
{
    public class DataService : ISprint6Task3V2
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int count = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++) 
                {
                    if (matrix[0, j] % 2 == 0)
                    {
                        matrix[0, j] = 0;
                    }
                }
            }
            return matrix;
        }
    }
}
