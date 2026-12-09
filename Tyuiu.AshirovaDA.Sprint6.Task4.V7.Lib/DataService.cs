using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.AshirovaDA.Sprint6.Task4.V7.Lib
{
    public class DataService : ISprint6Task4V7
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] result = new double[count];

            for (int i = 0; i < count; i++)
            {
                int x = startValue + i;

                // Проверка деления на ноль: знаменатель (x + 2)
                if (x == -2)
                {
                    result[i] = 0;
                    continue;
                }

                // Формула: cos(x) + (cos(x) / (x + 2)) - 3x
                double cosX = Math.Cos(x);
                double res = cosX + (cosX / (x + 2)) - 3 * x;

                // Округление до 2 знаков
                result[i] = Math.Round(res, 2);
            }

            return result;
        }
    }
}