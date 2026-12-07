using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.AshirovaDA.Sprint6.Task1.V2.Lib
{
    public class DataService : ISprint6Task1V2
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            // Вычисляем, сколько элементов будет в массиве
            int count = stopValue - startValue + 1;
            double[] result = new double[count];

            // Заполняем массив значениями функции
            for (int i = 0; i < count; i++)
            {
                int x = startValue + i;

                double denominator = Math.Sin(x) + 2;

                // Проверка деления на ноль
                if (Math.Abs(denominator) < 0.0001)
                {
                    result[i] = 0;
                }
                else
                {
                    // Формула: (5x + 2.5) / (sin(x) + 2) + 2x + 2
                    double res = (5 * x + 2.5) / denominator + 2 * x + 2;
                    result[i] = Math.Round(res, 2);
                }
            }

            return result;
        }
    }
}