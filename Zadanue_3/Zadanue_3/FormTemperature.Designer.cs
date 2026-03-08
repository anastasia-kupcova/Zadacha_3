namespace Zadanue_3
{
    partial class FormTemperature
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtCelsius = new System.Windows.Forms.TextBox();
            this.btnToFahrenheit = new System.Windows.Forms.Button();
            this.txtFahrenheit = new System.Windows.Forms.TextBox();
            this.btnToCelsius = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Ink Free", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(100, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(152, 34);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Термометр";
            // 
            // txtCelsius
            // 
            this.txtCelsius.BackColor = System.Drawing.Color.Black;
            this.txtCelsius.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtCelsius.ForeColor = System.Drawing.Color.White;
            this.txtCelsius.Location = new System.Drawing.Point(50, 80);
            this.txtCelsius.Name = "txtCelsius";
            this.txtCelsius.Size = new System.Drawing.Size(100, 30);
            this.txtCelsius.TabIndex = 1;
            // 
            // btnToFahrenheit
            // 
            this.btnToFahrenheit.BackColor = System.Drawing.Color.Black;
            this.btnToFahrenheit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToFahrenheit.Font = new System.Drawing.Font("Ink Free", 10F, System.Drawing.FontStyle.Bold);
            this.btnToFahrenheit.ForeColor = System.Drawing.Color.Aquamarine;
            this.btnToFahrenheit.Location = new System.Drawing.Point(170, 75);
            this.btnToFahrenheit.Name = "btnToFahrenheit";
            this.btnToFahrenheit.Size = new System.Drawing.Size(180, 40);
            this.btnToFahrenheit.TabIndex = 2;
            this.btnToFahrenheit.Text = "→ Фаренгейт";
            this.btnToFahrenheit.UseVisualStyleBackColor = false;
            this.btnToFahrenheit.Click += new System.EventHandler(this.btnToFahrenheit_Click);
            // 
            // txtFahrenheit
            // 
            this.txtFahrenheit.BackColor = System.Drawing.Color.Black;
            this.txtFahrenheit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtFahrenheit.ForeColor = System.Drawing.Color.White;
            this.txtFahrenheit.Location = new System.Drawing.Point(50, 140);
            this.txtFahrenheit.Name = "txtFahrenheit";
            this.txtFahrenheit.Size = new System.Drawing.Size(100, 30);
            this.txtFahrenheit.TabIndex = 3;
            // 
            // btnToCelsius
            // 
            this.btnToCelsius.BackColor = System.Drawing.Color.Black;
            this.btnToCelsius.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToCelsius.Font = new System.Drawing.Font("Ink Free", 10F, System.Drawing.FontStyle.Bold);
            this.btnToCelsius.ForeColor = System.Drawing.Color.DarkOrange;
            this.btnToCelsius.Location = new System.Drawing.Point(170, 135);
            this.btnToCelsius.Name = "btnToCelsius";
            this.btnToCelsius.Size = new System.Drawing.Size(180, 40);
            this.btnToCelsius.TabIndex = 4;
            this.btnToCelsius.Text = "→ Цельсий";
            this.btnToCelsius.UseVisualStyleBackColor = false;
            this.btnToCelsius.Click += new System.EventHandler(this.btnToCelsius_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Black;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Ink Free", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.Azure;
            this.btnClear.Location = new System.Drawing.Point(140, 191);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(112, 35);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblResult.ForeColor = System.Drawing.Color.White;
            this.lblResult.Location = new System.Drawing.Point(50, 250);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(0, 25);
            this.lblResult.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Ink Free", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(50, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Цельсий:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Ink Free", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(50, 120);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Фаренгейт:";
            // 
            // FormTemperature
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(435, 309);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnToCelsius);
            this.Controls.Add(this.txtFahrenheit);
            this.Controls.Add(this.btnToFahrenheit);
            this.Controls.Add(this.txtCelsius);
            this.Controls.Add(this.lblTitle);
            this.Name = "FormTemperature";
            this.Text = "Термометр";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtCelsius;
        private System.Windows.Forms.Button btnToFahrenheit;
        private System.Windows.Forms.TextBox txtFahrenheit;
        private System.Windows.Forms.Button btnToCelsius;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}