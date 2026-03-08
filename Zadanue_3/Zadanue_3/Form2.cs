using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zadanue_3
{
    public partial class Form2 : Form
    {
        public Form2(string taskName)
        {
            InitializeComponent();
            this.Text = taskName;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        // Метод для расчета скидки
        private double CalculateDiscount(double amount)
        {
            if (amount < 1000)
                return 0;
            else if (amount <= 5000)
                return 0.05; // 5%
            else
                return 0.10; // 10%
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверяем, введено ли число
                if (string.IsNullOrWhiteSpace(textBoxSum.Text))
                {
                    MessageBox.Show("Введите сумму покупки!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Парсим введенную сумму
                double amount = double.Parse(textBoxSum.Text);

                if (amount < 0)
                {
                    MessageBox.Show("Сумма не может быть отрицательной!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Получаем процент скидки
                double discountRate = CalculateDiscount(amount);
                double discountAmount = amount * discountRate;
                double totalAmount = amount - discountAmount;

                // Обновляем метки с результатами
                labelResult.Text = $"{amount:F2} руб.";
                labelDiscount.Text = $"{discountRate * 100}% ({discountAmount:F2} руб.)";
                labelTotal.Text = $"{totalAmount:F2} руб.";
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректное число!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Обработчик кнопки "Очистить"
        private void btnClear_Click(object sender, EventArgs e)
        {
            textBoxSum.Clear();
            labelResult.Text = "0 руб.";
            labelDiscount.Text = "0% (0 руб.)";
            labelTotal.Text = "0 руб.";
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
