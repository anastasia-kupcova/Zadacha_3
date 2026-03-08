using System;
using System.Windows.Forms;

namespace Zadanue_3
{
    public partial class FormTemperature : Form
    {
        public FormTemperature()
        {
            InitializeComponent();
        }

        // Конвертация Цельсий → Фаренгейт
        private double CelsiusToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }

        // Конвертация Фаренгейт → Цельсий
        private double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        // Цельсий → Фаренгейт
        private void btnToFahrenheit_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtCelsius.Text, out double celsius))
            {
                double fahrenheit = CelsiusToFahrenheit(celsius);
                lblResult.Text = $"{celsius}°C = {fahrenheit:F2}°F";
            }
            else
            {
                lblResult.Text = "Ошибка: введите число!";
                lblResult.ForeColor = System.Drawing.Color.Red;
            }
        }

        // Фаренгейт → Цельсий
        private void btnToCelsius_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtFahrenheit.Text, out double fahrenheit))
            {
                double celsius = FahrenheitToCelsius(fahrenheit);
                lblResult.Text = $"{fahrenheit}°F = {celsius:F2}°C";
            }
            else
            {
                lblResult.Text = "Ошибка: введите число!";
                lblResult.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCelsius.Text = "";
            txtFahrenheit.Text = "";
            lblResult.Text = "";
            lblResult.ForeColor = System.Drawing.Color.White;
        }
    }
}