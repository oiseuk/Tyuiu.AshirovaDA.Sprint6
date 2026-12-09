using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.AshirovaDA.Sprint6.Task5.V26.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task5.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();

            // Создаем временный файл для теста
            string tempPath = Path.GetTempFileName();

            // Записываем тестовые данные (те же, что в задании)
            File.WriteAllText(tempPath, "-17\n-10\n12\n-14,32\n5\n-7,84\n12,89\n-1,57\n-3,64\n-13,26\n-8,91\n-17,77\n35\n-9\n13,83\n12,76\n8,86\n10\n-1,49\n-7");

            // Вызываем метод
            string result = ds.CollectTextFromFile(tempPath);

            // Ожидаемый результат: числа, кратные 5
            string expected = "-10 5 35 10";

            Assert.AreEqual(expected, result);

            // Удаляем временный файл
            File.Delete(tempPath);
        }
    }
}