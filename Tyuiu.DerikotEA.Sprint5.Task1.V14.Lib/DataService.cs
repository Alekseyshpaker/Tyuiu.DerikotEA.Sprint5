using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.DerikotEA.Sprint5.Task1.V14.Lib
{
    public class DataService : ISprint5Task1V14
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");
            FileInfo fileInfo = new FileInfo(path);
            if (fileInfo.Exists)
            {
                File.Delete(path);
            }

            for (int x = startValue; x <= stopValue; x++)
            {
                double denom = x + 1.7;
                double y;
                if (denom == 0)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Round((Math.Sin(x) / denom) - Math.Cos(x) * 4 * x - 6, 2);
                }

                string strY = Convert.ToString(y);
                if (x != stopValue)
                {
                    File.AppendAllText(path, strY + Environment.NewLine);
                }
                else
                {
                    File.AppendAllText(path, strY);
                }
            }

            return path;
        }
    }
}
