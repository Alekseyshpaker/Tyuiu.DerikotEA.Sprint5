using Tyuiu.DerikotEA.Sprint5.Task0.V5.Lib;

namespace Tyuiu.DerikotEA.Sprint5.Task0.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(3);

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            Assert.AreEqual(true, fileExists);
            Assert.AreEqual("-0,223", File.ReadAllText(path).Replace('.', ','));
        }
    }
}
