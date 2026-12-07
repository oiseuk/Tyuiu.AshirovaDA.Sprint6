using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.AshirovaDA.Sprint6.Task1.V2.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task1.V2.Test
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
            int count = end - start + 1; // 11 элементов

            // Получаем массив от нашей программы
            double[] res = ds.GetMassFunction(start, end);

            // Проверяем длину массива
            Assert.AreEqual(count, res.Length);

            // Проверяем каждый элемент
            for (int i = 0; i < count; i++)
            {
                int x = start + i;
                double denominator = Math.Sin(x) + 2;

                double expected;
                if (Math.Abs(denominator) < 0.0001)
                {
                    expected = 0;
                }
                else
                {
                    double temp = (5 * x + 2.5) / denominator + 2 * x + 2;
                    expected = Math.Round(temp, 2);
                }

                // Сравниваем с точностью до 0.01
                Assert.AreEqual(expected, res[i], 0.01);
            }
        }
    }
}