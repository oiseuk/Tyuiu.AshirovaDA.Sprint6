using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.AshirovaDA.Sprint6.Task0.V4.Lib; // Подключение вашей библиотеки

namespace Tyuiu.AshirovaDA.Sprint6.Task0.V4
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            // Настройки самой формы
            this.Text = "Спринт 6 | Таск 0 | Вариант 4 | Аширова Д. А.";
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;

            // 1. Группа "Условие"
            GroupBox groupBoxCondition = new GroupBox();
            groupBoxCondition.Text = "Условие";
            groupBoxCondition.Location = new Point(20, 20);
            groupBoxCondition.Size = new Size(540, 150);
            this.Controls.Add(groupBoxCondition);

            Label labelTask = new Label();
            labelTask.Text = "Вычислить выражение по формуле";
            labelTask.Location = new Point(15, 25);
            labelTask.AutoSize = true;
            groupBoxCondition.Controls.Add(labelTask);

            PictureBox pictureBoxFormula = new PictureBox();
            pictureBoxFormula.Location = new Point(350, 20);
            pictureBoxFormula.Size = new Size(170, 100);
            pictureBoxFormula.BorderStyle = BorderStyle.FixedSingle;
            groupBoxCondition.Controls.Add(pictureBoxFormula);

            // 2. Группа "Ввод данных"
            GroupBox groupBoxInput = new GroupBox();
            groupBoxInput.Text = "Ввод данных";
            groupBoxInput.Location = new Point(20, 190);
            groupBoxInput.Size = new Size(250, 100);
            this.Controls.Add(groupBoxInput);

            Label labelX = new Label();
            labelX.Text = "Переменная X:";
            labelX.Location = new Point(15, 30);
            labelX.AutoSize = true;
            groupBoxInput.Controls.Add(labelX);

            TextBox textBoxX = new TextBox();
            textBoxX.Location = new Point(110, 27);
            textBoxX.Size = new Size(100, 20);
            groupBoxInput.Controls.Add(textBoxX);

            // 3. Группа "Вывод данных"
            GroupBox groupBoxOutput = new GroupBox();
            groupBoxOutput.Text = "Вывод данных";
            groupBoxOutput.Location = new Point(290, 190);
            groupBoxOutput.Size = new Size(270, 100);
            this.Controls.Add(groupBoxOutput);

            Label labelResult = new Label();
            labelResult.Text = "Результат:";
            labelResult.Location = new Point(15, 30);
            labelResult.AutoSize = true;
            groupBoxOutput.Controls.Add(labelResult);

            TextBox textBoxResult = new TextBox();
            textBoxResult.Location = new Point(90, 27);
            textBoxResult.Size = new Size(160, 20);
            textBoxResult.ReadOnly = true;
            groupBoxOutput.Controls.Add(textBoxResult);

            // 4. Кнопки
            Button buttonInfo = new Button();
            buttonInfo.Text = "?";
            buttonInfo.Location = new Point(400, 310);
            buttonInfo.Size = new Size(70, 30);
            buttonInfo.Click += (s, e) => {
                MessageBox.Show("Таск 0 выполнила студентка группы РППб-26-1 Аширова Диана Артёмовна",
                                "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            this.Controls.Add(buttonInfo);

            Button buttonDone = new Button();
            buttonDone.Text = "Выполнить";
            buttonDone.Location = new Point(480, 310);
            buttonDone.Size = new Size(80, 30);
            buttonDone.Click += (s, e) => {
                try
                {
                    DataService ds = new DataService();
                    int x = Convert.ToInt32(textBoxX.Text);
                    double res = ds.Calculate(x);
                    textBoxResult.Text = res.ToString();
                }
                catch (Exception)
                {
                    MessageBox.Show("Введите корректное целое число!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            this.Controls.Add(buttonDone);
        }
    }
}