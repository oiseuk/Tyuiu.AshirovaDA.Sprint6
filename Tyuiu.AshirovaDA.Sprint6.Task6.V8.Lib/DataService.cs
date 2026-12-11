using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.AshirovaDA.Sprint6.Task6.V8.Lib
{
    public class DataService : ISprint6Task6V8
    {
        public string CollectTextFromFile(string path)
        {
            // Читаем весь текст из файла
            string[] lines = File.ReadAllLines(path);
            StringBuilder result = new StringBuilder();

            // Проходим по каждой строке
            foreach (string line in lines)
            {
                // Разбиваем строку на слова по пробелам
                string[] words = line.Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string word in words)
                {
                    // Если в слове есть буква 'z' (регистрозависимо, как в задании)
                    // Если нужна и заглавная Z, то используйте word.Contains("z") || word.Contains("Z")
                    if (word.Contains("z"))
                    {
                        result.Append(word).Append(" ");
                    }
                }
            }

            // Возвращаем результат без лишнего пробела в конце
            return result.ToString().Trim();
        }
    }
}