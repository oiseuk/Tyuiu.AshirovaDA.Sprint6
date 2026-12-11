using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Tyuiu.AshirovaDA.Sprint6.Task6.V8.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task6.V8
{
    public partial class FormMain : Form
    {
        private TextBox textBoxIn;
        private TextBox textBoxOut;

        public FormMain()
        {
            this.Text = "Спринт 6 | Таск 6 | Вариант 8 | Аширова Д. А.";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // 1. Условие
            GroupBox groupBoxCondition = new GroupBox();
            groupBoxCondition.Text = "Условие";
            groupBoxCondition.Location = new Point(20, 20);
            groupBoxCondition.Size = new Size(640, 80);
            this.Controls.Add(groupBoxCondition);

            Label labelTask = new Label();
            labelTask.Text = "Загрузить файл в textBoxIn через openFileDialog. Вывести слова,\nв которых встречается 'z' в textBoxOut.";
            labelTask.Location = new Point(15, 25);
            labelTask.AutoSize = true;
            groupBoxCondition.Controls.Add(labelTask);

            // 2. Ввод (textBoxIn)
            GroupBox groupBoxInput = new GroupBox();
            groupBoxInput.Text = "Ввод данных (Файл)";
            groupBoxInput.Location = new Point(20, 110);
            groupBoxInput.Size = new Size(640, 150);
            this.Controls.Add(groupBoxInput);

            textBoxIn = new TextBox();
            textBoxIn.Location = new Point(15, 25);
            textBoxIn.Size = new Size(610, 110);
            textBoxIn.Multiline = true;
            textBoxIn.ScrollBars = ScrollBars.Vertical;
            groupBoxInput.Controls.Add(textBoxIn);

            // 3. Вывод (textBoxOut)
            GroupBox groupBoxOutput = new GroupBox();
            groupBoxOutput.Text = "Вывод данных (Результат)";
            groupBoxOutput.Location = new Point(20, 270);
            groupBoxOutput.Size = new Size(640, 120);
            this.Controls.Add(groupBoxOutput);

            textBoxOut = new TextBox();
            textBoxOut.Location = new Point(15, 25);
            textBoxOut.Size = new Size(610, 80);
            textBoxOut.Multiline = true;
            textBoxOut.ScrollBars = ScrollBars.Vertical;
            groupBoxOutput.Controls.Add(textBoxOut);

            // 4. Кнопки
            Button buttonInfo = new Button();
            buttonInfo.Text = "?";
            buttonInfo.Location = new Point(20, 410);
            buttonInfo.Size = new Size(70, 30);
            buttonInfo.Click += (s, e) => {
                MessageBox.Show("Таск 6 выполнила студентка группы РППб-26-1 Аширова Диана Артёмовна",
                                "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            this.Controls.Add(buttonInfo);

            Button buttonOpen = new Button();
            buttonOpen.Text = "Открыть файл";
            buttonOpen.Location = new Point(100, 410);
            buttonOpen.Size = new Size(120, 30);
            buttonOpen.Click += (s, e) => {
                try
                {
                    OpenFileDialog openFileDialog = new OpenFileDialog();
                    openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        // Выводим содержимое файла в textBoxIn
                        string content = File.ReadAllText(openFileDialog.FileName);
                        textBoxIn.Text = content;

                        // Получаем результат и выводим в textBoxOut
                        DataService ds = new DataService();
                        textBoxOut.Text = ds.CollectTextFromFile(openFileDialog.FileName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            this.Controls.Add(buttonOpen);
        }
    }
}