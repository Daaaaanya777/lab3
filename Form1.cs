using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

            private void button1_Click(object sender, EventArgs e)
            {
                // Переменные для хранения чисел
                double x, y, result;

                // Пытаемся преобразовать текст из textBoxX в число double
                bool isXValid = double.TryParse(textBox1.Text, out x);
                if (!isXValid)
                {
                    MessageBox.Show("Неверный формат числа X!");
                    return; // Прерываем выполнение, если введено не число
                }

                // Пытаемся преобразовать текст из textBoxY в число double
                bool isYValid = double.TryParse(textBox2.Text, out y);
                if (!isYValid)
                {
                    MessageBox.Show("Неверный формат числа Y!");
                    return;
                }

                // Вычисляем выражение по формуле задания №5: 2 * (5 * x + 6 * y) / 5
                result = 2 * (5 * x + 6 * y) / 5;

                // Выводим результат в labelResult, округлив до 2 знаков после запятой
                label2.Text = result.ToString("F2");
            }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
    }

