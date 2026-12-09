using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.AshirovaDA.Sprint6.Task2.V9.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task2.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int start = -5;
            int end = 5;

            // Получаем массив от программы
            double[] res = ds.GetMassFunction(start, end);

            // Проверяем длину массива (11 элементов)
            Assert.AreEqual(11, res.Length);

            // Проверяем каждый элемент по формуле
            for (int i = 0; i < res.Length; i++)
            {
                int x = start + i;
                double denominator = Math.Sin(x) - 3 + x;

                double expected;
                if (Math.Abs(denominator) < 0.0001)
                {
                    expected = 0;
                }
                else
                {
                    double temp = ((3 * x - 1.5) / denominator) + 2;
                    expected = Math.Round(temp, 2);
                }

                // Сравниваем с точностью до 0.01
                Assert.AreEqual(expected, res[i], 0.01);
            }
        }
    }
}