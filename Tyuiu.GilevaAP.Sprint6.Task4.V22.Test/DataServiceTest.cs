using Tyuiu.GilevaAP.Sprint6.Task4.V22.Lib;
namespace Tyuiu.GilevaAP.Sprint6.Task4.V22.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void Example()
        {
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;
            int len = (stopValue - startValue) + 1;
            double[] valueArrayWait = new double[len];
            valueArrayWait[0] = 8.04;
            valueArrayWait[1] = 6.68;
            valueArrayWait[2] = 4.84;
            valueArrayWait[3] = 1.76;
            valueArrayWait[4] = 0.45;
            valueArrayWait[5] = 0.50;
            valueArrayWait[6] = -0.87;
            valueArrayWait[7] = -2.42;
            valueArrayWait[8] = -3.88;
            valueArrayWait[9] = -6.83;
            valueArrayWait[10] = -8.88;
            double[] res = ds.GetMassFunction(startValue, stopValue);
            CollectionAssert.AreEqual(valueArrayWait, res);
        }
    }
}
