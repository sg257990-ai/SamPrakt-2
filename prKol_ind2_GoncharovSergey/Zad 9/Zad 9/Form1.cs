using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace Zad_9
{
    public partial class Form1 : Form
    {
        private string[] studentsData;
        public Form1()
        {
            InitializeComponent();
        }
        private bool IsSuccess(string line)
        {
            string[] parts = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 8)
            {
                int grade1 = int.Parse(parts[4]);
                int grade2 = int.Parse(parts[5]);
                int grade3 = int.Parse(parts[6]);
                return grade1 >= 3 && grade2 >= 3 && grade3 >= 3;
            }
            return false;
        }
        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (studentsData == null || studentsData.Length == 0)
            {
                MessageBox.Show("Сначала загрузите файл!");
                return;
            }

            textBox3.Clear();

            Queue<string> successQueue = new Queue<string>();
            Queue<string> failQueue = new Queue<string>();

            foreach (string line in studentsData)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                if (IsSuccess(line))
                    successQueue.Enqueue(line);
                else
                    failQueue.Enqueue(line);
            }

            textBox3.AppendText("=== УСПЕШНО СДАВШИЕ ===\r\n\r\n");
            while (successQueue.Count > 0)
            {
                textBox3.AppendText(successQueue.Dequeue() + Environment.NewLine);
            }

            textBox3.AppendText("\r\n=== ОСТАЛЬНЫЕ СТУДЕНТЫ ===\r\n\r\n");
            while (failQueue.Count > 0)
            {
                textBox3.AppendText(failQueue.Dequeue() + Environment.NewLine);
            }

            MessageBox.Show("Готово!");
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = openFileDialog1.FileName;
                textBox2.Clear();

                try
                {
                    studentsData = File.ReadAllLines(openFileDialog1.FileName);
                    foreach (string line in studentsData)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                            textBox2.AppendText(line + Environment.NewLine);
                    }
                    MessageBox.Show($"Загружено {studentsData.Length} студентов", "Информация");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }
    }
}
