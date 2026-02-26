namespace examen
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TextBoxSueldo = new TextBox();
            label1 = new Label();
            buttonCalcular = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // TextBoxSueldo
            // 
            TextBoxSueldo.BackColor = SystemColors.InactiveCaption;
            TextBoxSueldo.Location = new Point(80, 95);
            TextBoxSueldo.Name = "TextBoxSueldo";
            TextBoxSueldo.Size = new Size(207, 23);
            TextBoxSueldo.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Highlight;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(36, 49);
            label1.Name = "label1";
            label1.Size = new Size(318, 32);
            label1.TabIndex = 1;
            label1.Text = "Ingrese su sueldo mensual";
            label1.Click += label1_Click;
            // 
            // buttonCalcular
            // 
            buttonCalcular.Location = new Point(151, 134);
            buttonCalcular.Name = "buttonCalcular";
            buttonCalcular.Size = new Size(75, 23);
            buttonCalcular.TabIndex = 2;
            buttonCalcular.Text = "Calcular";
            buttonCalcular.UseVisualStyleBackColor = true;
            buttonCalcular.Click += buttonCalcular_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 179);
            label2.Name = "label2";
            label2.Size = new Size(157, 15);
            label2.TabIndex = 4;
            label2.Text = "IMPUESTO SOBRE LA RENTA";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 253);
            label3.Name = "label3";
            label3.Size = new Size(120, 15);
            label3.TabIndex = 5;
            label3.Text = "SUELDO TOTAL NETO";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 213);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 7;
            label4.Text = "label4";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(36, 286);
            label5.Name = "label5";
            label5.Size = new Size(38, 15);
            label5.TabIndex = 8;
            label5.Text = "label5";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(506, 330);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(buttonCalcular);
            Controls.Add(label1);
            Controls.Add(TextBoxSueldo);
            Name = "Form1";
            Text = "Aplicacion para ISR ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TextBoxSueldo;
        private Label label1;
        private Button buttonCalcular;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
