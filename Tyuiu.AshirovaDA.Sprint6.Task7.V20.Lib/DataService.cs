using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.AshirovaDA.Sprint6.Task7.V20.Lib
{
    public class DataService : ISprint6Task7V20
    {
        public int[,] GetMatrix(string path)
        {
            // Читаем все строки из файла
            string[] lines = File.ReadAllLines(path);

            int rows = lines.Length;
            int cols = lines[0].Split(';').Length; // предполагаем разделитель ';'

            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] values = lines[i].Split(';');
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = Convert.ToInt32(values[j]);
                }
            }

            // Изменяем 3-й столбец (индекс 2)
            for (int i = 0; i < rows; i++)
            {
                int val = matrix[i, 2];
                // Если значение в диапазоне от 1 до 20, меняем на 111
                if (val >= 1 && val <= 20)
                {
                    matrix[i, 2] = 111;
                }
            }

            return matrix;
        }
    }
}