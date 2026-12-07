using Tyuiu.GilevaAP.Sprint6.Task6.V8.Lib;
namespace Tyuiu.GilevaAP.Sprint6.Task6.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void Example()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            File.WriteAllText(path, "NnhEZ RizdogMOZpcb GqzgGQOdWpd ztMvvn");

            string res = ds.CollectTextFromFile(path);
            File.Delete(path);
            Assert.AreEqual("RizdogMOZpcb GqzgGQOdWpd ztMvvn", res);
        }
    }
}
