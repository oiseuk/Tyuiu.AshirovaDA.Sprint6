using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.AshirovaDA.Sprint6.Task5.V26.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task5.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            // Создаем временный файл
            string tempPath = Path.GetTempFileName();

            // Записываем тестовые данные
            File.WriteAllText(tempPath, "-17\n-10\n12\n-14,32\n5\n-7,84\n12,89\n-1,57\n-3,64\n-13,26\n-8,91\n-17,77\n35\n-9\n13,83\n12,76\n8,86\n10\n-1,49\n-7");

            // Вызываем метод (он возвращает массив)
            double[] result = ds.LoadFromDataFile(tempPath);

            // Ожидаемые значения: -10, 5, 35, 10
            double[] expected = { -10, 5, 35, 10 };

            // Проверяем длину массива
            Assert.AreEqual(expected.Length, result.Length);

            // Проверяем каждый элемент
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], result[i]);
            }

            // Удаляем временный файл
            File.Delete(tempPath);
        }
    }
}