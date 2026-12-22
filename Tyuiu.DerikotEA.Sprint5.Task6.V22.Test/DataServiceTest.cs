using Tyuiu.DerikotEA.Sprint5.Task6.V22.Lib;

namespace Tyuiu.DerikotEA.Sprint5.Task6.V22.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask6V22_Test.txt");
            File.WriteAllText(path, "Сумма и программа на сто грамм.");

            int res = ds.LoadFromDataFile(path);
            Assert.AreEqual(3, res);

            if (File.Exists(path)) File.Delete(path);
        }
    }
}
