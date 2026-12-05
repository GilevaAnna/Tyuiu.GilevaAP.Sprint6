using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GilevaAP.Sprint6.Task5.V12.Lib
{
    public class DataService : ISprint6Task5V12
    {
        public int len = 0;
        public double[] LoadFromDataFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            len = lines.Length;

            double[] numsArray = new double[len];
            for (int i = 0; i < len; i++)
            {
                string line = lines[i].Trim().Replace(',', '.');
                double val = double.Parse(line, CultureInfo.InvariantCulture);
                numsArray[i] = Math.Round(val, 3);
            }
            numsArray = numsArray.Where(val => val % 5 != 0).ToArray();
            return numsArray;
        }
    }
}
