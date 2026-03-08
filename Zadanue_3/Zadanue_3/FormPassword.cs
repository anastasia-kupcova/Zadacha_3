using System;
using System.Linq;
using System.Windows.Forms;

namespace Zadanue_3
{
    public partial class FormPassword : Form
    {
        public FormPassword()
        {
            InitializeComponent();
        }

        private bool CheckPasswordLength(string password)
        {
            return password.Length >= 8;
        }

        private bool CheckPasswordDigits(string password)
        {
            return password.Any(char.IsDigit);
        }

        private string ShowPasswordStrength(string password)
        {
            bool hasLength = CheckPasswordLength(password);
            bool hasDigits = CheckPasswordDigits(password);

            if (hasLength && hasDigits)
                return "Надёжный";
            else if (hasLength || hasDigits)
                return "Средний";
            else
                return "Слабый";
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text;

            bool lengthOk = CheckPasswordLength(password);
            lblLength.Text = $"Длина: {(lengthOk ? "OK (≥8 символов)" : "Меньше 8 символов")}";
            lblLength.ForeColor = lengthOk ? System.Drawing.Color.Green : System.Drawing.Color.Red;

            bool digitsOk = CheckPasswordDigits(password);
            lblDigits.Text = $"Цифры: {(digitsOk ? "Есть цифры" : "Нет цифр")}";
            lblDigits.ForeColor = digitsOk ? System.Drawing.Color.Green : System.Drawing.Color.Red;

            string strength = ShowPasswordStrength(password);
            lblStrength.Text = $"Надежность: {strength}";

            switch (strength)
            {
                case "Надёжный":
                    lblStrength.ForeColor = System.Drawing.Color.Green;
                    break;
                case "Средний":
                    lblStrength.ForeColor = System.Drawing.Color.Orange;
                    break;
                case "Слабый":
                    lblStrength.ForeColor = System.Drawing.Color.Red;
                    break;
            }

            lblResult.Text = $"Результат: {strength}";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPassword.Text = "";
            lblLength.Text = "Длина: ";
            lblDigits.Text = "Цифры: ";
            lblStrength.Text = "Надежность: ";
            lblResult.Text = "";

            // Сброс цветов
            lblLength.ForeColor = System.Drawing.Color.White;
            lblDigits.ForeColor = System.Drawing.Color.White;
            lblStrength.ForeColor = System.Drawing.Color.White;
        }
    }
}