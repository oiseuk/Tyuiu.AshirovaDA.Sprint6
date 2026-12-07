using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.AshirovaDA.Sprint6.Task0.V4.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task0.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            // Вызываем метод с x = 3 (как в задании)
            double res = ds.Calculate(3);

            // Ожидаемое значение: 2.4*(27) + 0.4*(9) - 1.4*(3) + 4.1 = 68.3
            double wait = 68.3;

            // Проверка
            Assert.AreEqual(wait, res);
        }
    }
}