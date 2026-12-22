using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.DerikotEA.Sprint5.Task7.V15.Lib
{
    public class DataService : ISprint5Task7V15
    {
        public string LoadDataAndSave(string path)
        {
            string pathSaveFile = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V15.txt");
            if (File.Exists(pathSaveFile))
            {
                File.Delete(pathSaveFile);
            }

            string content = File.ReadAllText(path);
            string result = Regex.Replace(content, @"\b\w{2}\b", "");
            result = Regex.Replace(result, @" {2,}", " ").Trim();

            File.WriteAllText(pathSaveFile, result);
            return pathSaveFile;
        }
    }
}
