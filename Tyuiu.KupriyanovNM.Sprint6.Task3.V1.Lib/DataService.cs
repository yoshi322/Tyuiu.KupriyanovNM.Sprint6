using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KupriyanovNM.Sprint6.Task3.V1.Lib
{
    public class DataService : ISprint6Task3V1
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            int columns = matrix.Length / rows;

            // Сортировка строк по первому столбцу (пузырьком)
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < rows - 1; j++)
                {
                    if (matrix[j, 0] > matrix[j + 1, 0])
                    {
                        // Меняем местами ВСЮ СТРОКУ целиком
                        for (int k = 0; k < columns; k++)
                        {
                            int temp = matrix[j, k];
                            matrix[j, k] = matrix[j + 1, k];
                            matrix[j + 1, k] = temp;
                        }
                    }
                }
            }

            return matrix;
        }
    }
}
