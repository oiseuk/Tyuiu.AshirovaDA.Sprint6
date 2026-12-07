using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.AshirovaDA.Sprint6.Task1.V2.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task1.V2
{
    public partial class FormMain : Form
    {
        // Выносим textBoxResult на уровень класса, чтобы он был доступен везде
        private TextBox textBoxResult;

        public FormMain()
        {
            this.Text = "Спринт 6 | Таск 1 | Вариант 2 | Аширова Д. А.";
            this.Size = new Size(650, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Группа "Условие"
            GroupBox groupBoxCondition = new GroupBox();
            groupBoxCondition.Text = "Условие";
            groupBoxCondition.Location = new Point(20, 20);
            groupBoxCondition.Size = new Size(590, 80);
            this.Controls.Add(groupBoxCondition);

            Label labelTask = new Label();
            labelTask.Text = "Вывести таблицу значений функции на диапазоне [-5; 5] с шагом 1.\nПроверить деление на ноль. Округлить до 2 знаков.";
            labelTask.Location = new Point(15, 25);
            labelTask.AutoSize = true;
            groupBoxCondition.Controls.Add(labelTask);

            // Группа "Ввод данных"
            GroupBox groupBoxInput = new GroupBox();
            groupBoxInput.Text = "Ввод данных";
            groupBoxInput.Location = new Point(20, 110);
            groupBoxInput.Size = new Size(200, 120);
            this.Controls.Add(groupBoxInput);

            Label labelStart = new Label() { Text = "Начало:", Location = new Point(15, 30), AutoSize = true };
            TextBox textBoxStart = new TextBox() { Text = "-5", Location = new Point(80, 27), Size = new Size(100, 20) };

            Label labelEnd = new Label() { Text = "Конец:", Location = new Point(15, 70), AutoSize = true };
            TextBox textBoxEnd = new TextBox() { Text = "5", Location = new Point(80, 67), Size = new Size(100, 20) };

            groupBoxInput.Controls.AddRange(new Control[] { labelStart, textBoxStart, labelEnd, textBoxEnd });

            // Группа "Вывод данных"
            GroupBox groupBoxOutput = new GroupBox();
            groupBoxOutput.Text = "Вывод данных";
            groupBoxOutput.Location = new Point(240, 110);
            groupBoxOutput.Size = new Size(370, 280);
            this.Controls.Add(groupBoxOutput);

            // Настраиваем вынесенный textBoxResult
            textBoxResult = new TextBox();
            textBoxResult.Location = new Point(15, 20);
            textBoxResult.Size = new Size(340, 245);
            textBoxResult.Multiline = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.ReadOnly = true;
            textBoxResult.Font = new Font("Consolas", 10);
            groupBoxOutput.Controls.Add(textBoxResult);

            // Кнопки
            Button buttonInfo = new Button();
            buttonInfo.Text = "?";
            buttonInfo.Location = new Point(20, 250);
            buttonInfo.Size = new Size(70, 30);
            buttonInfo.Click += (s, e) => {
                MessageBox.Show("Таск 1 выполнила студентка группы РППб-26-1 Аширова Диана Артёмовна",
                                "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            this.Controls.Add(buttonInfo);

            Button buttonDone = new Button();
            buttonDone.Text = "Выполнить";
            buttonDone.Location = new Point(100, 250);
            buttonDone.Size = new Size(120, 30);
            buttonDone.Click += (s, e) => {
                try
                {
                    DataService ds = new DataService();
                    int start = Convert.ToInt32(textBoxStart.Text);
                    int end = Convert.ToInt32(textBoxEnd.Text);

                    // Получаем массив
                    double[] results = ds.GetMassFunction(start, end);

                    // Теперь textBoxResult виден, так как он объявлен в начале класса
                    textBoxResult.Clear();
                    textBoxResult.AppendText($"{"X",-10} | {"F(X)",-10}\r\n");
                    textBoxResult.AppendText(new string('-', 25) + "\r\n");

                    for (int i = 0; i < results.Length; i++)
                    {
                        int x = start + i;
                        textBoxResult.AppendText($"{x,-10} | {results[i],-10}\r\n");
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Введите корректные числа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            this.Controls.Add(buttonDone);
        }
    }
}