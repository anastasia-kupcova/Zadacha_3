namespace Zadanue_3
{
    partial class FormMain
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnTask3 = new System.Windows.Forms.Button();
            this.btnTask2 = new System.Windows.Forms.Button();
            this.btnTask1 = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnTask3
            // 
            this.btnTask3.BackColor = System.Drawing.Color.Black;
            this.btnTask3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTask3.Font = new System.Drawing.Font("Ink Free", 12F, System.Drawing.FontStyle.Bold);
            this.btnTask3.ForeColor = System.Drawing.Color.White;
            this.btnTask3.Location = new System.Drawing.Point(25, 135);
            this.btnTask3.Name = "btnTask3";
            this.btnTask3.Size = new System.Drawing.Size(250, 50);
            this.btnTask3.TabIndex = 2;
            this.btnTask3.Text = "Термометр";
            this.btnTask3.UseVisualStyleBackColor = false;
            this.btnTask3.Click += new System.EventHandler(this.btnTask3_Click);
            // 
            // btnTask2
            // 
            this.btnTask2.BackColor = System.Drawing.Color.Black;
            this.btnTask2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTask2.Font = new System.Drawing.Font("Ink Free", 12F, System.Drawing.FontStyle.Bold);
            this.btnTask2.ForeColor = System.Drawing.Color.White;
            this.btnTask2.Location = new System.Drawing.Point(25, 75);
            this.btnTask2.Name = "btnTask2";
            this.btnTask2.Size = new System.Drawing.Size(250, 50);
            this.btnTask2.TabIndex = 1;
            this.btnTask2.Text = "Проверка пароля";
            this.btnTask2.UseVisualStyleBackColor = false;
            this.btnTask2.Click += new System.EventHandler(this.btnTask2_Click);
            // 
            // btnTask1
            // 
            this.btnTask1.BackColor = System.Drawing.Color.Black;
            this.btnTask1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTask1.Font = new System.Drawing.Font("Ink Free", 12F, System.Drawing.FontStyle.Bold);
            this.btnTask1.ForeColor = System.Drawing.Color.White;
            this.btnTask1.Location = new System.Drawing.Point(25, 15);
            this.btnTask1.Name = "btnTask1";
            this.btnTask1.Size = new System.Drawing.Size(250, 50);
            this.btnTask1.TabIndex = 0;
            this.btnTask1.Text = "Калькулятор скидок";
            this.btnTask1.UseVisualStyleBackColor = false;
            this.btnTask1.Click += new System.EventHandler(this.btnTask1_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.btnTask3);
            this.panel1.Controls.Add(this.btnTask2);
            this.panel1.Controls.Add(this.btnTask1);
            this.panel1.Location = new System.Drawing.Point(100, 150);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(300, 200);
            this.panel1.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Ink Free", 16.2F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(132, 60);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(243, 34);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Выберите задачу:";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(482, 403);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.panel1);
            this.Name = "FormMain";
            this.Text = "Выбор задачи";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnTask1;
        private System.Windows.Forms.Button btnTask2;
        private System.Windows.Forms.Button btnTask3;
        private System.Windows.Forms.Label lblTitle;
    }
}