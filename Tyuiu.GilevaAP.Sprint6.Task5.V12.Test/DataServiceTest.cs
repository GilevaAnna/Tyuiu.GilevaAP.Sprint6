using Tyuiu.GilevaAP.Sprint6.Task5.V12.Lib;
namespace Tyuiu.GilevaAP.Sprint6.Task5.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void Example()
        {
            DataService ds = new DataService();
            string path = Path.Combine(Path.GetTempPath(), "InputDataFileTask5V12.txt");
            File.WriteAllLines(path, new string[] { "1.5", "2.0", "3.5", "4.0", "5.0", "6.0" });
            FileInfo fileinfo = new FileInfo(path);
            bool fileExists = fileinfo.Exists;
            Assert.AreEqual(true, fileExists);
            File.Delete(path);
        }
    }
}
