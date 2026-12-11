using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.AshirovaDA.Sprint6.Task6.V8.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task6.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();

            string tempPath = Path.GetTempFileName();

            File.WriteAllText(tempPath, "HqrXl jNJC VLjXpq PAlR NnhEZ MNfYeB\nTwlB vpZoG RwZn qdsTS RizdogMOZpCb\nGGLDMUi AWkgYPxilmC GqzgGQOdWpd\nfPF NR ztMvvn XVZeHq HIwMbmO pvjFv\nMvGuVH BsmobjdwMQ VkNPKjfSHmgKrU");

            string result = ds.CollectTextFromFile(tempPath);

            // ТОЛЬКО те слова, где есть строчная 'z'
            string expected = "RizdogMOZpCb GqzgGQOdWpd ztMvvn";

            Assert.AreEqual(expected, result);

            File.Delete(tempPath);
        }
    }
}