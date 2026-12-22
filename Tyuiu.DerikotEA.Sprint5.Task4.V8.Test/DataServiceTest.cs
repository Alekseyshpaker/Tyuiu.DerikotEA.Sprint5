using Tyuiu.DerikotEA.Sprint5.Task4.V8.Lib;

namespace Tyuiu.DerikotEA.Sprint5.Task4.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask4V8_Test.txt");
            File.WriteAllText(path, "1.5");

            double res = ds.LoadFromDataFile(path);
            Assert.AreEqual(5.256, res);

            if (File.Exists(path)) File.Delete(path);
        }
    }
}
