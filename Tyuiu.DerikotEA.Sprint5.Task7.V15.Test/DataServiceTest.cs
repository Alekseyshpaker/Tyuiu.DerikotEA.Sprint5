using Tyuiu.DerikotEA.Sprint5.Task7.V15.Lib;

namespace Tyuiu.DerikotEA.Sprint5.Task7.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V15_Test.txt");
            File.WriteAllText(path, "Это не то слово на два");

            string savePath = ds.LoadDataAndSave(path);
            FileInfo fileInfo = new FileInfo(savePath);
            Assert.AreEqual(true, fileInfo.Exists);
            Assert.AreEqual("Это слово два", File.ReadAllText(savePath));

            if (File.Exists(path)) File.Delete(path);
        }
    }
}
