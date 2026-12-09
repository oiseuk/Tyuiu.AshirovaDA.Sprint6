using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.AshirovaDA.Sprint6.Task5.V26.Lib
{
    public class DataService : ISprint6Task5V26
    {
        public double[] LoadFromDataFile(string path)
        {
            // Читаем все строки из файла
            string[] lines = File.ReadAllLines(path);
            List<double> result = new List<double>();

            foreach (string line in lines)
            {
                // Убираем лишние пробелы и заменяем запятую на точку для парсинга
                string cleanLine = line.Trim().Replace(',', '.');

                if (double.TryParse(cleanLine, NumberStyles.Any, CultureInfo.InvariantCulture, out double num))
                {
                    // Проверяем, кратно ли число 5
                    if (num % 5 == 0)
                    {
                        // Округляем до 3 знаков и добавляем в список
                        result.Add(Math.Round(num, 3));
                    }
                }
            }

            // Возвращаем массив
            return result.ToArray();
        }
    }
}