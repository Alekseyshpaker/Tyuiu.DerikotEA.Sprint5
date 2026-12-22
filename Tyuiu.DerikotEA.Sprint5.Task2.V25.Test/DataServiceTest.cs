using Tyuiu.DerikotEA.Sprint5.Task2.V25.Lib;

namespace Tyuiu.DerikotEA.Sprint5.Task2.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();
            int[,] matrix = new int[3, 3]
            {
                { 4, 8, 5 },
                { 1, 4, 2 },
                { 4, 9, 9 }
            };

            string path = ds.SaveToFileTextData(matrix);
            FileInfo fileInfo = new FileInfo(path);
            Assert.AreEqual(true, fileInfo.Exists);
        }
    }
}
