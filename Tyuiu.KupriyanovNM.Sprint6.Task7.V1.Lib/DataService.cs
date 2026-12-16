using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KupriyanovNM.Sprint6.Task7.V1.Lib
{
    public class DataService : ISprint6Task7V1
    {
        public int[,] GetMatrix(string path)
        {
            string fileData = File.ReadAllText(path);
            fileData = fileData.Replace("\r\n", "\n");

            string[] lines = fileData.Split(
                new char[] { '\n' },
                StringSplitOptions.RemoveEmptyEntries
            );

            int rows = lines.Length;
            int columns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(';');

                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(line_r[c]);
                }
            }

            // Во втором столбце отрицательные числа заменяем на 1
            for (int r = 0; r < rows; r++)
            {
                if (arrayValues[r, 1] < 0)
                {
                    arrayValues[r, 1] = 1;
                }
            }

            return arrayValues;
        }
    }
}
