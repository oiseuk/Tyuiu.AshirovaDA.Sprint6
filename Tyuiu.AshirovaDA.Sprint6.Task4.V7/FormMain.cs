using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Tyuiu.AshirovaDA.Sprint6.Task4.V7.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task4.V7
{
    public partial class FormMain : Form
    {
        private TextBox textBoxResult;

        public FormMain()
        {
            this.Text = "Спринт 6 | Таск 4 | Вариант 7 | Аширова Д. А.";
            this.Size = new Size(650, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Условие
            GroupBox groupBoxCondition = new GroupBox();
            groupBoxCondition.Text = "Условие";
            groupBoxCondition.Location = new Point(20, 20);
            groupBoxCondition.Size = new Size(590, 80);
            this.Controls.Add(groupBoxCondition);

            Label labelTask = new Label();
            labelTask.Text = "Вывести таблицу значений функции на [-5; 5] с шагом 1.\nСохранить результат в файл при нажатии кнопки.";
            labelTask.Location = new Point(15, 25);
            labelTask.AutoSize = true;
            groupBoxCondition.Controls.Add(labelTask);

            // Вывод
            GroupBox groupBoxOutput = new GroupBox();
            groupBoxOutput.Text = "Вывод данных";
            groupBoxOutput.Location = new Point(20, 110);
            groupBoxOutput.Size = new Size(590, 300);
            this.Controls.Add(groupBoxOutput);

            textBoxResult = new TextBox();
            textBoxResult.Location = new Point(15, 20);
            textBoxResult.Size = new Size(560, 260);
            textBoxResult.Multiline = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.ReadOnly = true;
            textBoxResult.Font = new Font("Consolas", 10);
            groupBoxOutput.Controls.Add(textBoxResult);

            // Кнопки
            Button buttonInfo = new Button();
            buttonInfo.Text = "?";
            buttonInfo.Location = new Point(20, 420);
            buttonInfo.Size = new Size(70, 30);
            buttonInfo.Click += (s, e) => {
                MessageBox.Show("Таск 4 выполнила студентка группы РППб-26-1 Аширова Диана Артёмовна",
                                "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            this.Controls.Add(buttonInfo);

            Button buttonDone = new Button();
            buttonDone.Text = "Выполнить и сохранить";
            buttonDone.Location = new Point(100, 420);
            buttonDone.Size = new Size(180, 30);
            buttonDone.Click += (s, e) => {
                try
                {
                    DataService ds = new DataService();
                    double[] results = ds.GetMassFunction(-5, 5);

                    textBoxResult.Clear();
                    textBoxResult.AppendText($"{"X",-10} | {"F(X)",-10}\r\n");
                    textBoxResult.AppendText(new string('-', 25) + "\r\n");

                    string filePath = "OutPutFileTask4V7.txt";
                    File.WriteAllText(filePath, ""); // Очищаем файл

                    for (int i = 0; i < results.Length; i++)
                    {
                        int x = -5 + i;
                        string line = $"{x,-10} | {results[i],-10}\r\n";
                        textBoxResult.AppendText(line);

                        // Сохраняем в файл
                        File.AppendAllText(filePath, line);
                    }

                    MessageBox.Show("Данные сохранены в файл " + filePath, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            this.Controls.Add(buttonDone);
        }
    }
}