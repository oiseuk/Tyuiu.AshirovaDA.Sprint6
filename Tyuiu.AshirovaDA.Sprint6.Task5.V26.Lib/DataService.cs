using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.AshirovaDA.Sprint6.Task5.V26.Lib
{
    public class DataService : ISprint6Task6V26
    {
        public string CollectTextFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            StringBuilder result = new StringBuilder();

            foreach (string line in lines)
            {
                string cleanLine = line.Trim().Replace(',', '.');

                if (double.TryParse(cleanLine, NumberStyles.Any, CultureInfo.InvariantCulture, out double num))
                {
                    if (num % 5 == 0)
                    {
                        double rounded = Math.Round(num, 3);
                        result.Append(rounded.ToString(CultureInfo.InvariantCulture)).Append(" ");
                    }
                }
            }

            return result.ToString().Trim();
        }
    }
}