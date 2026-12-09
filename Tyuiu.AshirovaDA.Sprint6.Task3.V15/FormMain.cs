using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.AshirovaDA.Sprint6.Task3.V15.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task3.V15
{
    public partial class FormMain : Form
    {
        private DataGridView dataGridViewResult;

        public FormMain()
        {
            this.Text = "Спринт 6 | Таск 3 | Вариант 15 | Аширова Д. А.";
            this.Size = new Size(650, 550);
            this.StartPosition = FormStartPosition.CenterScreen;

            // 1. Условие
            GroupBox groupBoxCondition = new GroupBox();
            groupBoxCondition.Text = "Условие";
            groupBoxCondition.Location = new Point(20, 20);
            groupBoxCondition.Size = new Size(590, 80);
            this.Controls.Add(groupBoxCondition);

            Label labelTask = new Label();
            labelTask.Text = "Дан массив 5 на 5. Выполнить сортировку по возрастанию в третьем столбце.\nРезультат вывести в DataGridView.";
            labelTask.Location = new Point(15, 25);
            labelTask.AutoSize = true;
            groupBoxCondition.Controls.Add(labelTask);

            // 2. Вывод данных
            GroupBox groupBoxOutput = new GroupBox();
            groupBoxOutput.Text = "Вывод данных";
            groupBoxOutput.Location = new Point(20, 110);
            groupBoxOutput.Size = new Size(590, 330);
            this.Controls.Add(groupBoxOutput);

            dataGridViewResult = new DataGridView();
            dataGridViewResult.Location = new Point(15, 20);
            dataGridViewResult.Size = new Size(560, 290);
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.RowHeadersVisible = false;
            dataGridViewResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            groupBoxOutput.Controls.Add(dataGridViewResult);

            // 3. Кнопки
            Button buttonInfo = new Button();
            buttonInfo.Text = "?";
            buttonInfo.Location = new Point(20, 460);
            buttonInfo.Size = new Size(70, 30);
            buttonInfo.Click += (s, e) => {
                MessageBox.Show("Таск 3 выполнила студентка группы РППб-26-1 Аширова Диана Артёмовна",
                                "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            this.Controls.Add(buttonInfo);

            Button buttonDone = new Button();
            buttonDone.Text = "Выполнить";
            buttonDone.Location = new Point(100, 460);
            buttonDone.Size = new Size(120, 30);
            buttonDone.Click += (s, e) => {
                try
                {
                    DataService ds = new DataService();

                    // Исходная матрица
                    int[,] matrix = new int[,] {
                        { 33, 28, 31, 19, 4 },
                        { 1, 32, -3, -17, -12 },
                        { 24, -19, 26, 31, -3 },
                        { 30, -16, 29, 28, 8 },
                        { 30, 5, 11, 7, 32 }
                    };

                    int[,] results = ds.Calculate(matrix);

                    // Очищаем таблицу
                    dataGridViewResult.Rows.Clear();
                    dataGridViewResult.Columns.Clear();

                    // Создаем 5 столбцов
                    for (int j = 0; j < 5; j++)
                    {
                        dataGridViewResult.Columns.Add($"Col{j}", $"Столбец {j + 1}");
                    }

                    // Заполняем строки
                    for (int i = 0; i < 5; i++)
                    {
                        dataGridViewResult.Rows.Add();
                        for (int j = 0; j < 5; j++)
                        {
                            dataGridViewResult.Rows[i].Cells[j].Value = results[i, j];
                        }
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Ошибка при выводе матрицы!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            this.Controls.Add(buttonDone);
        }
    }
}