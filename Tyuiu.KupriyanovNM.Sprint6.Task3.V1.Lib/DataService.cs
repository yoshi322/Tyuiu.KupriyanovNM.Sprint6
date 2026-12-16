using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KupriyanovNM.Sprint6.Task3.V1.Lib
{
    public class DataService : ISprint6Task3V1
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = i + 1; j < rows; j++)
                {
                    if (matrix[i, 0] > matrix[j, 0])
                    {
                        int temp = matrix[i, 0];
                        matrix[i, 0] = matrix[j, 0];
                        matrix[j, 0] = temp;
                    }
                }
            }

            return matrix;
        }
    }
    }
}
