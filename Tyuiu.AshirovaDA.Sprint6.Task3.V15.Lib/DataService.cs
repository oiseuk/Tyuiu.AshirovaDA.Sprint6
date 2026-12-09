using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.AshirovaDA.Sprint6.Task3.V15.Lib
{
    public class DataService : ISprint6Task3V15
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            // Сортировка строк по значению в 3-м столбце (индекс 2)
            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = i + 1; j < rows; j++)
                {
                    // Если значение в текущей строке больше, чем в следующей — меняем строки местами
                    if (matrix[i, 2] > matrix[j, 2])
                    {
                        for (int k = 0; k < cols; k++)
                        {
                            int temp = matrix[i, k];
                            matrix[i, k] = matrix[j, k];
                            matrix[j, k] = temp;
                        }
                    }
                }
            }

            return matrix;
        }
    }
}