using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.AshirovaDA.Sprint6.Task5.V26.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task5.V26
{
    public partial class FormMain : Form
    {
        private DataGridView dataGridViewResult;
        private Chart chartResult;

        public FormMain()
        {
            this.Text = "Спринт 6 | Таск 5 | Вариант 26 | Аширова Д. А.";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // 1. Условие
            GroupBox groupBoxCondition = new GroupBox();
            groupBoxCondition.Text = "Условие";
            groupBoxCondition.Location = new Point(20, 20);
            groupBoxCondition.Size = new Size(740, 60);
            this.Controls.Add(groupBoxCondition);

            Label labelTask = new Label();
            labelTask.Text = "Вывести все числа, кратные 5. Построить диаграмму по этим значениям.";
            labelTask.Location = new Point(15, 25);
            labelTask.AutoSize = true;
            groupBoxCondition.Controls.Add(labelTask);

            // 2. DataGridView
            GroupBox groupBoxOutput = new GroupBox();
            groupBoxOutput.Text = "Вывод данных";
            groupBoxOutput.Location = new Point(20, 90);
            groupBoxOutput.Size = new Size(360, 450);
            this.Controls.Add(groupBoxOutput);

            dataGridViewResult = new DataGridView();
            dataGridViewResult.Location = new Point(15, 20);
            dataGridViewResult.Size = new Size(330, 410);
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.RowHeadersVisible = false;
            dataGridViewResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            groupBoxOutput.Controls.Add(dataGridViewResult);

            // 3. Chart
            GroupBox groupBoxChart = new GroupBox();
            groupBoxChart.Text = "Диаграмма";
            groupBoxChart.Location = new Point(400, 90);
            groupBoxChart.Size = new Size(360, 450);
            this.Controls.Add(groupBoxChart);

            chartResult = new Chart();
            chartResult.Location = new Point(15, 20);
            chartResult.Size = new Size(330, 410);

            ChartArea chartArea = new ChartArea();
            chartResult.ChartAreas.Add(chartArea);

            Series series = new Series();
            series.ChartType = SeriesChartType.Column;
            series.Name = "Кратные 5";
            chartResult.Series.Add(series);

            groupBoxChart.Controls.Add(chartResult);

            // 4. Кнопки
            Button buttonInfo = new Button();
            buttonInfo.Text = "?";
            buttonInfo.Location = new Point(20, 550);
            buttonInfo.Size = new Size(70, 30);
            buttonInfo.Click += (s, e) => {
                MessageBox.Show("Таск 5 выполнила студентка группы РППб-26-1 Аширова Диана Артёмовна",
                                "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            this.Controls.Add(buttonInfo);

            Button buttonDone = new Button();
            buttonDone.Text = "Выполнить";
            buttonDone.Location = new Point(100, 550);
            buttonDone.Size = new Size(120, 30);
            buttonDone.Click += (s, e) => {
                try
                {
                    DataService ds = new DataService();

                    // ЖЕСТКИЙ ПУТЬ К ФАЙЛУ (убедитесь, что он существует)
                    string path = @"C:\Users\Home\Desktop\Уник ТИУ\Tyuiu.AshirovaDA.Sprint6\Tyuiu.AshirovaDA.Sprint6.Task5.V26\bin\Debug\net8.0-windows\InPutDataFileTask5V26.txt";

                    if (!File.Exists(path))
                    {
                        MessageBox.Show("Файл не найден по пути:\n" + path);
                        return;
                    }

                    // Получаем массив чисел (так как метод LoadFromDataFile)
                    double[] results = ds.LoadFromDataFile(path);

                    dataGridViewResult.Rows.Clear();
                    dataGridViewResult.Columns.Clear();
                    dataGridViewResult.Columns.Add("Value", "Кратные 5");

                    chartResult.Series[0].Points.Clear();

                    if (results.Length > 0)
                    {
                        for (int i = 0; i < results.Length; i++)
                        {
                            dataGridViewResult.Rows.Add(results[i]);
                            chartResult.Series[0].Points.AddXY(i + 1, results[i]);
                        }
                    }
                    else
                    {
                        MessageBox.Show("В файле нет чисел, кратных 5.", "Результат");
                    }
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