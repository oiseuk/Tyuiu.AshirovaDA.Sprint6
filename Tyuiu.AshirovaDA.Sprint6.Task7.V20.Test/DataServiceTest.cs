using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.AshirovaDA.Sprint6.Task7.V20.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task7.V20.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();

            // 1. Создаем временный файл для теста
            string tempPath = Path.GetTempFileName();

            // 2. Записываем в него тестовую матрицу (с разделителем ';')
            // 3-й столбец (индекс 2): 11, 11, 12, 0, 0, -14, -6, -14, 16, -14
            // Из них в диапазон 1..20 попадают: 11, 11, 12, 16
            string testData =
                "-1;-3;11;3\n" +
                "-5;18;11;-19\n" +
                "4;17;12;-18\n" +
                "10;-17;0;0\n" +
                "18;15;0;-20\n" +
                "13;13;-14;20\n" +
                "15;-1;-6;19\n" +
                "18;-8;-14;10\n" +
                "-16;7;16;-5\n" +
                "-10;-8;-14;-8";

            File.WriteAllText(tempPath, testData);

            // 3. Вызываем метод
            int[,] result = ds.GetMatrix(tempPath);

            // 4. Проверяем результаты (3-й столбец, индекс 2)
            // Ожидаем, что 11, 11, 12, 16 заменятся на 111
            Assert.AreEqual(111, result[0, 2]); // было 11
            Assert.AreEqual(111, result[1, 2]); // было 11
            Assert.AreEqual(111, result[2, 2]); // было 12
            Assert.AreEqual(0, result[3, 2]);   // было 0 (не в диапазоне)
            Assert.AreEqual(0, result[4, 2]);   // было 0 (не в диапазоне)
            Assert.AreEqual(-14, result[5, 2]); // было -14 (не в диапазоне)
            Assert.AreEqual(-6, result[6, 2]);  // было -6 (не в диапазоне)
            Assert.AreEqual(-14, result[7, 2]); // было -14 (не в диапазоне)
            Assert.AreEqual(111, result[8, 2]); // было 16
            Assert.AreEqual(-14, result[9, 2]); // было -14 (не в диапазоне)

            // 5. Удаляем временный файл
            File.Delete(tempPath);
        }
    }
}