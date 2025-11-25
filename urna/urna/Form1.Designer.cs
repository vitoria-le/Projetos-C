namespace urna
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
            txtNumero = new TextBox();
            btn1 = new Button();
            btn0 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn7 = new Button();
            button1 = new Button();
            btn9 = new Button();
            btnConfirmar = new Button();
            btnCorrige = new Button();
            btnBranco = new Button();
            btnresultado = new Button();
            SuspendLayout();
            // 
            // txtNumero
            // 
            txtNumero.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNumero.Location = new Point(12, 141);
            txtNumero.Name = "txtNumero";
            txtNumero.ReadOnly = true;
            txtNumero.Size = new Size(266, 61);
            txtNumero.TabIndex = 0;
            txtNumero.TextAlign = HorizontalAlignment.Center;
            // 
            // btn1
            // 
            btn1.Location = new Point(346, 141);
            btn1.Name = "btn1";
            btn1.Size = new Size(112, 34);
            btn1.TabIndex = 2;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // btn0
            // 
            btn0.Location = new Point(489, 316);
            btn0.Name = "btn0";
            btn0.Size = new Size(112, 34);
            btn0.TabIndex = 3;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += btn0_Click;
            // 
            // btn2
            // 
            btn2.Location = new Point(489, 141);
            btn2.Name = "btn2";
            btn2.Size = new Size(112, 34);
            btn2.TabIndex = 4;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += btn2_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(633, 141);
            btn3.Name = "btn3";
            btn3.Size = new Size(112, 34);
            btn3.TabIndex = 5;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += btn3_Click;
            // 
            // btn4
            // 
            btn4.Location = new Point(346, 206);
            btn4.Name = "btn4";
            btn4.Size = new Size(112, 34);
            btn4.TabIndex = 6;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += btn4_Click;
            // 
            // btn5
            // 
            btn5.Location = new Point(489, 206);
            btn5.Name = "btn5";
            btn5.Size = new Size(112, 34);
            btn5.TabIndex = 7;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += btn5_Click;
            // 
            // btn6
            // 
            btn6.Location = new Point(633, 206);
            btn6.Name = "btn6";
            btn6.Size = new Size(112, 34);
            btn6.TabIndex = 8;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += btn6_Click;
            // 
            // btn7
            // 
            btn7.Location = new Point(346, 262);
            btn7.Name = "btn7";
            btn7.Size = new Size(112, 34);
            btn7.TabIndex = 9;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += btn7_Click;
            // 
            // button1
            // 
            button1.Location = new Point(489, 262);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 10;
            button1.Text = "8";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btn8_Click;
            // 
            // btn9
            // 
            btn9.Location = new Point(633, 262);
            btn9.Name = "btn9";
            btn9.Size = new Size(112, 34);
            btn9.TabIndex = 11;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += btn9_Click;
            // 
            // btnConfirmar
            // 
            btnConfirmar.BackColor = Color.DarkGreen;
            btnConfirmar.Font = new Font("Segoe UI", 10F);
            btnConfirmar.Location = new Point(633, 366);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(137, 63);
            btnConfirmar.TabIndex = 12;
            btnConfirmar.Text = "CONFIRMAR";
            btnConfirmar.TextAlign = ContentAlignment.TopCenter;
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnCorrige
            // 
            btnCorrige.BackColor = Color.Maroon;
            btnCorrige.Font = new Font("Segoe UI", 8F);
            btnCorrige.Location = new Point(476, 382);
            btnCorrige.Name = "btnCorrige";
            btnCorrige.Size = new Size(112, 47);
            btnCorrige.TabIndex = 13;
            btnCorrige.Text = "CORRIGE";
            btnCorrige.TextAlign = ContentAlignment.TopCenter;
            btnCorrige.UseVisualStyleBackColor = false;
            btnCorrige.Click += btnCorrige_Click;
            // 
            // btnBranco
            // 
            btnBranco.BackColor = Color.White;
            btnBranco.Font = new Font("Segoe UI", 8F);
            btnBranco.Location = new Point(333, 382);
            btnBranco.Name = "btnBranco";
            btnBranco.Size = new Size(112, 47);
            btnBranco.TabIndex = 14;
            btnBranco.Text = "BRANCO";
            btnBranco.TextAlign = ContentAlignment.TopCenter;
            btnBranco.UseVisualStyleBackColor = false;
            btnBranco.Click += btnBranco_Click;
            // 
            // btnresultado
            // 
            btnresultado.Location = new Point(633, 39);
            btnresultado.Name = "btnresultado";
            btnresultado.Size = new Size(112, 34);
            btnresultado.TabIndex = 15;
            btnresultado.Text = "resultado";
            btnresultado.UseVisualStyleBackColor = true;
            btnresultado.Click += btnresultado_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnresultado);
            Controls.Add(btnBranco);
            Controls.Add(btnCorrige);
            Controls.Add(btnConfirmar);
            Controls.Add(btn9);
            Controls.Add(button1);
            Controls.Add(btn7);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn0);
            Controls.Add(btn1);
            Controls.Add(txtNumero);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Urna";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNumero;
        private Button btn1;
        private Button btn0;
        private Button btn2;
        private Button btn3;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btn7;
        private Button button1;
        private Button btn9;
        private Button btnConfirmar;
        private Button btnCorrige;
        private Button btnBranco;
        private Button btnresultado;
    }
}
