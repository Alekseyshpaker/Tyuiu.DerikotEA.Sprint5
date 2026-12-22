using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.DerikotEA.Sprint5.Task5.V7.Lib
{
    public class DataService : ISprint5Task5V7
    {
        public double LoadFromDataFile(string path)
        {
            string content = File.ReadAllText(path);
            string[] tokens = content.Split(new char[] { ' ', '\n', '\r', '\t', ';' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                string normalized = token.Trim().Replace(',', '.');
                if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                {
                    if (val % 1 == 0 && val >= 0)
                    {
                        int n = (int)val;
                        double fact = 1;
                        for (int i = 2; i <= n; i++)
                        {
                            fact *= i;
                        }
                        return Math.Round(fact, 3);
                    }
                }
            }

            return 0;
        }
    }
}
