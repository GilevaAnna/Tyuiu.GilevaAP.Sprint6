using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GilevaAP.Sprint6.Task1.V20.Lib
{
    public class DataService : ISprint6Task1V20
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue  - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;
            for (int i = startValue; i <= stopValue; i++) 
            {
                double znam = Math.Cos(i) - 2 * i;
                double sini = Math.Sin(i);
                double y;
                if (znam == 0)
                {
                    y = 0;
                }
                else
                {
                    y = (2 * i - 3) / znam + 5 * i - sini;
                    y = Math.Round(y, 2);
                }
                valueArray[count] = y;
                count++;
            }
            return valueArray;
        }
    }
}
