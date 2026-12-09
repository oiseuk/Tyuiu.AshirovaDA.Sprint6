using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.AshirovaDA.Sprint6.Task4.V7.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task4.V7.Test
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

            double[] res = ds.GetMassFunction(start, end);

            // Проверяем, что массив имеет правильную длину (11 элементов)
            Assert.AreEqual(11, res.Length);

            // Проверяем, что при x = -2 (это 4-й элемент в массиве, индекс 3) возвращается 0
            // (от -5 до 5: -5, -4, -3, -2 - это индексы 0, 1, 2, 3)
            Assert.AreEqual(0, res[3]);

            // Проверим первое значение (x = -5)
            // cos(-5) + cos(-5)/(-3) - 3*(-5) = 0.2836 + (-0.0945) + 15 = 15.19
            Assert.AreEqual(15.19, res[0], 0.01);
        }
    }
}