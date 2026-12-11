using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Tyuiu.AshirovaDA.Sprint6.Task7.V20.Lib;

namespace Tyuiu.AshirovaDA.Sprint6.Task7.V20
{
    public partial class FormMain : Form
    {
        private DataGridView dataGridViewIn;
        private DataGridView dataGridViewOut;

        public FormMain()
        {
            InitializeComponent();

            this.Text = "Спринт 6 | Таск 7 | Вариант 20 | Аширова Д. А.";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            // --- ПАНЕЛЬ С КНОПКАМИ ---
            ToolStrip toolStrip = new ToolStrip();
            toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip.Padding = new Padding(10, 5, 10, 5);
            toolStrip.ImageScalingSize = new Size(32, 32);
            this.Controls.Add(toolStrip);

            ToolStripButton btnOpen = new ToolStripButton();
            btnOpen.ToolTipText = "Открыть файл";
            btnOpen.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnOpen.Image = LoadIcon("file.png");
            btnOpen.Click += (s, e) => OpenFile();
            toolStrip.Items.Add(btnOpen);

            ToolStripButton btnDone = new ToolStripButton();
            btnDone.ToolTipText = "Выполнить обработку данных";
            btnDone.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnDone.Image = LoadIcon("vipolnit.png");
            btnDone.Click += (s, e) => ProcessMatrix();
            toolStrip.Items.Add(btnDone);

            ToolStripButton btnSave = new ToolStripButton();
            btnSave.ToolTipText = "Сохранить в файл";
            btnSave.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnSave.Image = LoadIcon(@"C:\Users\Home\Downloads\save_file_disk_open_searsh_loading_clipboard_1513.png");
            btnSave.Click += (s, e) => SaveFile();
            toolStrip.Items.Add(btnSave);

            ToolStripButton btnInfo = new ToolStripButton();
            btnInfo.ToolTipText = "Справка";
            btnInfo.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnInfo.Image = LoadIcon("help_question_1566.png");
            btnInfo.Alignment = ToolStripItemAlignment.Right;
            btnInfo.Click += (s, e) => ShowAboutBox(); // Вызов своего окна
            toolStrip.Items.Add(btnInfo);

            // --- БЛОК "УСЛОВИЕ" ---
            GroupBox groupBoxTask = new GroupBox();
            groupBoxTask.Text = "Условие";
            groupBoxTask.Location = new Point(10, 40);
            groupBoxTask.Size = new Size(this.ClientSize.Width - 30, 70);
            groupBoxTask.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(groupBoxTask);

            Label lblTask = new Label();
            lblTask.Text = "Дан файл InPutFileTask7V20.csv в котором хранится матрица целочисленных значений. Загрузить файл через openFileDialog в объект dataGridViewIn. Изменить в третьем столбце значения в диапазоне от 1 до 20 на 111. Результат вывести в объект dataGridViewOut. Сохранить результат в файл OutPutFileTask7.csv через saveFileDialog.";
            lblTask.Location = new Point(10, 20);
            lblTask.Size = new Size(groupBoxTask.Width - 20, 45);
            lblTask.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxTask.Controls.Add(lblTask);

            // --- ЛЕВАЯ ТАБЛИЦА ---
            Label lblIn = new Label() { Text = "Ввод:", Location = new Point(20, 120), AutoSize = true };
            this.Controls.Add(lblIn);

            dataGridViewIn = new DataGridView();
            dataGridViewIn.Location = new Point(20, 140);
            dataGridViewIn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dataGridViewIn.Size = new Size(600, 500);
            dataGridViewIn.AllowUserToAddRows = false;
            dataGridViewIn.RowHeadersVisible = false;
            this.Controls.Add(dataGridViewIn);

            // --- ПРАВАЯ ТАБЛИЦА ---
            Label lblOut = new Label() { Text = "Вывод:", Location = new Point(650, 120), AutoSize = true };
            this.Controls.Add(lblOut);

            dataGridViewOut = new DataGridView();
            dataGridViewOut.Location = new Point(650, 140);
            dataGridViewOut.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dataGridViewOut.Size = new Size(600, 500);
            dataGridViewOut.AllowUserToAddRows = false;
            dataGridViewOut.RowHeadersVisible = false;
            this.Controls.Add(dataGridViewOut);

            // --- АДАПТАЦИЯ ПОД РАЗМЕР ОКНА ---
            this.Resize += (s, e) =>
            {
                int halfWidth = (this.ClientSize.Width - 60) / 2;
                dataGridViewIn.Size = new Size(halfWidth, this.ClientSize.Height - 180);
                dataGridViewOut.Location = new Point(halfWidth + 40, 140);
                dataGridViewOut.Size = new Size(halfWidth, this.ClientSize.Height - 180);
                lblOut.Location = new Point(halfWidth + 40, 120);
                groupBoxTask.Size = new Size(this.ClientSize.Width - 30, 70);
            };
        }

        // --- МЕТОД ДЛЯ ОКНА "СПРАВКА" ---
        private void ShowAboutBox()
        {
            Form aboutForm = new Form();
            aboutForm.Text = "О программе";
            aboutForm.Size = new Size(500, 250);
            aboutForm.StartPosition = FormStartPosition.CenterParent;
            aboutForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            aboutForm.MaximizeBox = false;
            aboutForm.MinimizeBox = false;

            
            PictureBox pic = new PictureBox();
            pic.Location = new Point(20, 20);
            pic.Size = new Size(100, 120);
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BorderStyle = BorderStyle.FixedSingle;
     
            pic.Image = LoadIcon(@"C:\Users\Home\Desktop\Уник ТИУ\Tyuiu.AshirovaDA.Sprint6\Tyuiu.AshirovaDA.Sprint6.Task7.V20\bin\Debug\net8.0-windows\png\я.jpg");
            aboutForm.Controls.Add(pic);

            // Текст
            Label lblInfo = new Label();
            lblInfo.Text = "Разработчик: Аширова Д. А.\nГруппа: РППб-26-1\n\nПрограмма разработана в рамках изучения языка C#\n\nТюменский индустриальный университет (c) 2026\nВысшая школа цифровых технологий\n\nВнутреннее имя: Tyuiu.Sprint6.Task7.V20";
            lblInfo.Location = new Point(140, 20);
            lblInfo.AutoSize = true;
            aboutForm.Controls.Add(lblInfo);

            // Кнопка ОК
            Button btnOk = new Button();
            btnOk.Text = "ОК";
            btnOk.Location = new Point(400, 170);
            btnOk.Size = new Size(75, 25);
            btnOk.Click += (s, e) => aboutForm.Close();
            aboutForm.Controls.Add(btnOk);

            aboutForm.ShowDialog();
        }

        private Image LoadIcon(string fileName)
        {
            try
            {
                if (File.Exists(fileName)) return Image.FromFile(fileName);
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "png", fileName);
                if (File.Exists(path)) return Image.FromFile(path);
                path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
                if (File.Exists(path)) return Image.FromFile(path);
            }
            catch { }
            return null;
        }

        private void OpenFile()
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV files (*.csv)|*.csv";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string[] lines = File.ReadAllLines(ofd.FileName);
                int cols = lines[0].Split(';').Length;

                dataGridViewIn.Rows.Clear();
                dataGridViewIn.Columns.Clear();
                for (int j = 0; j < cols; j++) dataGridViewIn.Columns.Add("", "");

                foreach (string line in lines)
                {
                    dataGridViewIn.Rows.Add(line.Split(';'));
                }
            }
        }

        private void ProcessMatrix()
        {
            try
            {
                string tempPath = Path.GetTempFileName();
                using (StreamWriter sw = new StreamWriter(tempPath))
                {
                    for (int i = 0; i < dataGridViewIn.RowCount; i++)
                    {
                        string[] row = new string[dataGridViewIn.ColumnCount];
                        for (int j = 0; j < dataGridViewIn.ColumnCount; j++)
                            row[j] = dataGridViewIn.Rows[i].Cells[j].Value.ToString();
                        sw.WriteLine(string.Join(";", row));
                    }
                }

                DataService ds = new DataService();
                int[,] matrix = ds.GetMatrix(tempPath);

                dataGridViewOut.Rows.Clear();
                dataGridViewOut.Columns.Clear();
                for (int j = 0; j < matrix.GetLength(1); j++) dataGridViewOut.Columns.Add("", "");

                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    object[] row = new object[matrix.GetLength(1)];
                    for (int j = 0; j < matrix.GetLength(1); j++)
                        row[j] = matrix[i, j];
                    dataGridViewOut.Rows.Add(row);
                }

                File.Delete(tempPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void SaveFile()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    for (int i = 0; i < dataGridViewOut.RowCount; i++)
                    {
                        string[] row = new string[dataGridViewOut.ColumnCount];
                        for (int j = 0; j < dataGridViewOut.ColumnCount; j++)
                            row[j] = dataGridViewOut.Rows[i].Cells[j].Value.ToString();
                        sw.WriteLine(string.Join(";", row));
                    }
                }
                MessageBox.Show("Файл сохранен!");
            }
        }
    }
}