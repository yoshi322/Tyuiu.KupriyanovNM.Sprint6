using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KupriyanovNM.Sprint6.Task5.V17.Lib
{
    public class DataService : ISprint6Task5V17
    {
        public int len = 0;

        public double[] LoadFromDataFile(string path)
        {
            len = 0;

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        len++;
                    }
                }
            }

            double[] numsArray = new double[len];

            int index = 0;
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        // Заменяем запятую на точку и парсим независимо от языка Windows
                        string normalized = line.Trim().Replace(",", ".");
                        numsArray[index] = Math.Round(double.Parse(normalized, CultureInfo.InvariantCulture), 3);
                        index++;
                    }
                }
            }

            // Оставляем только отрицательные числа
            numsArray = numsArray.Where(val => val < 0).ToArray();

            return numsArray;
        }
    }
}
