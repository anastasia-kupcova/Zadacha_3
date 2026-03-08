using System;
using System.Windows.Forms;

namespace Zadanue_3
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void btnTask1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2("Калькулятор скидок - Задача 1");
            form2.FormClosed += (s, args) => this.Show();
            form2.Show();
            this.Hide();
        }

        private void btnTask2_Click(object sender, EventArgs e)
        {
            FormPassword formPassword = new FormPassword();
            formPassword.FormClosed += (s, args) => this.Show();
            formPassword.Show();
            this.Hide();
        }

        private void btnTask3_Click(object sender, EventArgs e)
        {
            FormTemperature formTemperature = new FormTemperature();
            formTemperature.FormClosed += (s, args) => this.Show();
            formTemperature.Show();
            this.Hide();
        }
    }
}