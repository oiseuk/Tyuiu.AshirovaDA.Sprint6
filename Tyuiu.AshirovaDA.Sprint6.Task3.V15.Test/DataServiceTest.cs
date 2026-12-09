using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.AshirovaDA.Sprint6.Task3.V15.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task3.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            // Исходная матрица 5х5 (взята из задания)
            int[,] matrix = new int[,] {
                { 33, 28, 31, 19, 4 },
                { 1, 32, -3, -17, -12 },
                { 24, -19, 26, 31, -3 },
                { 30, -16, 29, 28, 8 },
                { 30, 5, 11, 7, 32 }
            };

            // Ожидаемый результат (строки отсортированы по 3-му столбцу: -3, 11, 26, 29, 31)
            int[,] expected = new int[,] {
                { 1, 32, -3, -17, -12 },
                { 30, 5, 11, 7, 32 },
                { 24, -19, 26, 31, -3 },
                { 30, -16, 29, 28, 8 },
                { 33, 28, 31, 19, 4 }
            };

            int[,] actual = ds.Calculate(matrix);

            // Сравниваем каждый элемент
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Assert.AreEqual(expected[i, j], actual[i, j]);
                }
            }
        }
    }
}