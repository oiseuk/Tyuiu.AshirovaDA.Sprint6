using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.AshirovaDA.Sprint6.Task2.V9.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task2.V9
{
    public partial class FormMain : Form
    {
        private DataGridView dataGridViewResult;

        public FormMain()
        {
            this.Text = "Спринт 6 | Таск 2 | Вариант 9 | Аширова Д. А.";
            this.Size = new Size(650, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // 1. Условие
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

            // 2. Ввод данных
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

            // 3. Вывод данных (DataGridView)
            GroupBox groupBoxOutput = new GroupBox();
            groupBoxOutput.Text = "Вывод данных";
            groupBoxOutput.Location = new Point(240, 110);
            groupBoxOutput.Size = new Size(370, 330);
            this.Controls.Add(groupBoxOutput);

            dataGridViewResult = new DataGridView();
            dataGridViewResult.Location = new Point(15, 20);
            dataGridViewResult.Size = new Size(340, 290);
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.RowHeadersVisible = false;
            dataGridViewResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            groupBoxOutput.Controls.Add(dataGridViewResult);

            // 4. Кнопки
            Button buttonInfo = new Button();
            buttonInfo.Text = "?";
            buttonInfo.Location = new Point(20, 400);
            buttonInfo.Size = new Size(70, 30);
            buttonInfo.Click += (s, e) => {
                MessageBox.Show("Таск 2 выполнила студентка группы РППб-26-1 Аширова Диана Артёмовна",
                                "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            this.Controls.Add(buttonInfo);

            Button buttonDone = new Button();
            buttonDone.Text = "Выполнить";
            buttonDone.Location = new Point(100, 400);
            buttonDone.Size = new Size(120, 30);
            buttonDone.Click += (s, e) => {
                try
                {
                    DataService ds = new DataService();
                    int start = Convert.ToInt32(textBoxStart.Text);
                    int end = Convert.ToInt32(textBoxEnd.Text);

                    double[] results = ds.GetMassFunction(start, end);

                    dataGridViewResult.Rows.Clear();
                    dataGridViewResult.Columns.Clear();

                    dataGridViewResult.Columns.Add("X", "X");
                    dataGridViewResult.Columns.Add("F(X)", "F(X)");

                    for (int i = 0; i < results.Length; i++)
                    {
                        int x = start + i;
                        dataGridViewResult.Rows.Add(x, results[i]);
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