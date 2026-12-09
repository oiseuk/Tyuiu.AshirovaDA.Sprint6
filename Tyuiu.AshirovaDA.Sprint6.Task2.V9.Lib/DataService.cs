using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.AshirovaDA.Sprint6.Task2.V9.Lib
{
    public class DataService : ISprint6Task2V9
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] result = new double[count];

            for (int i = 0; i < count; i++)
            {
                int x = startValue + i;

                // Знаменатель: sin(x) - 3 + x
                double denominator = Math.Sin(x) - 3 + x;

                // Проверка деления на ноль
                if (Math.Abs(denominator) < 0.0001)
                {
                    result[i] = 0;
                }
                else
                {
                    // Формула: (3x - 1.5) / (sin(x) - 3 + x) + 2
                    double res = ((3 * x - 1.5) / denominator) + 2;
                    result[i] = Math.Round(res, 2);
                }
            }

            return result;
        }
    }
}