using Tyuiu.GilevaAP.Sprint6.Task0.V26.Lib;
namespace Tyuiu.GilevaAP.Sprint6.Task0.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void Examplee()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(3);
            double wait = 0.769;
            Assert.AreEqual(res, wait);
        }
    }
}
