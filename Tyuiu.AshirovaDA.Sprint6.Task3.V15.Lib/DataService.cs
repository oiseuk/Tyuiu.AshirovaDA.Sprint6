using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.AshirovaDA.Sprint6.Task3.V15.Lib
{
    public class DataService : ISprint6Task3V15
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);

            // 1. Вытаскиваем весь 3-й столбец (индекс 2) в отдельный массив
            int[] column = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                column[i] = matrix[i, 2];
            }

            // 2. Сортируем этот столбец по возрастанию (пузырьком)
            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = i + 1; j < rows; j++)
                {
                    if (column[i] > column[j])
                    {
                        int temp = column[i];
                        column[i] = column[j];
                        column[j] = temp;
                    }
                }
            }

            // 3. Возвращаем отсортированные значения обратно в матрицу
            for (int i = 0; i < rows; i++)
            {
                matrix[i, 2] = column[i];
            }

            return matrix;
        }
    }
}