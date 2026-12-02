using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GilevaAP.Sprint6.Task2.V16.Lib
{
    public class DataService : ISprint6Task2V16
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double cosx = Math.Cos(x);
                double sinx = Math.Sin(x);
                double y;
                if ((x-0.4) == 0)
                {
                    y = 0;
                }
                else
                {
                    y = cosx/(x-0.4) + sinx*8*x +2;
                    y = Math.Round(y, 2);
                }
                valueArray[count] = y;
                count++;
            }
            return valueArray;
        }
    }
}
