using Tyuiu.DerikotEA.Sprint5.Task5.V7.Lib;

namespace Tyuiu.DerikotEA.Sprint5.Task5.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask5V7_Test.txt");
            File.WriteAllText(path, "12.5 5 3.14 4");

            double res = ds.LoadFromDataFile(path);
            Assert.AreEqual(120, res);

            if (File.Exists(path)) File.Delete(path);
        }
    }
}
