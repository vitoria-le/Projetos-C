
namespace livre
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
            btnPedra = new Button();
            btnPapel = new Button();
            btnTesoura = new Button();
            lblPC = new Label();
            lblResultado = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // btnPedra
            // 
            btnPedra.BackgroundImage = Properties.Resources.pedra;
            btnPedra.BackgroundImageLayout = ImageLayout.Stretch;
            btnPedra.FlatStyle = FlatStyle.Flat;
            btnPedra.Location = new Point(62, 77);
            btnPedra.Name = "btnPedra";
            btnPedra.Size = new Size(114, 81);
            btnPedra.TabIndex = 0;
            btnPedra.UseVisualStyleBackColor = true;
            btnPedra.Click += btnPedra_Click;
            // 
            // btnPapel
            // 
            btnPapel.BackgroundImage = Properties.Resources.papel;
            btnPapel.BackgroundImageLayout = ImageLayout.Stretch;
            btnPapel.FlatStyle = FlatStyle.Flat;
            btnPapel.Location = new Point(303, 77);
            btnPapel.Name = "btnPapel";
            btnPapel.Size = new Size(119, 81);
            btnPapel.TabIndex = 1;
            btnPapel.UseVisualStyleBackColor = true;
            btnPapel.Click += btnPapel_Click;
            // 
            // btnTesoura
            // 
            btnTesoura.BackgroundImage = Properties.Resources.tesoura;
            btnTesoura.BackgroundImageLayout = ImageLayout.Stretch;
            btnTesoura.FlatStyle = FlatStyle.Flat;
            btnTesoura.Location = new Point(522, 77);
            btnTesoura.Name = "btnTesoura";
            btnTesoura.Size = new Size(126, 81);
            btnTesoura.TabIndex = 2;
            btnTesoura.UseVisualStyleBackColor = true;
            btnTesoura.Click += btnTesoura_Click;
            // 
            // lblPC
            // 
            lblPC.AutoSize = true;
            lblPC.Location = new Point(205, 253);
            lblPC.Name = "lblPC";
            lblPC.Size = new Size(26, 25);
            lblPC.TabIndex = 3;
            lblPC.Text = "\"\"";
            lblPC.Click += lblPC_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(182, 319);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(26, 25);
            lblResultado.TabIndex = 4;
            lblResultado.Text = "\"\"";
            lblResultado.Click += lblResultado_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(62, 253);
            label1.Name = "label1";
            label1.Size = new Size(137, 25);
            label1.TabIndex = 5;
            label1.Text = "COMPUTADOR:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(64, 319);
            label2.Name = "label2";
            label2.Size = new Size(112, 25);
            label2.TabIndex = 6;
            label2.Text = "RESULTADO:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(62, 33);
            label3.Name = "label3";
            label3.Size = new Size(99, 25);
            label3.TabIndex = 7;
            label3.Text = "JOGADOR ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(735, 471);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblResultado);
            Controls.Add(lblPC);
            Controls.Add(btnTesoura);
            Controls.Add(btnPapel);
            Controls.Add(btnPedra);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PEDRA PAPEL TESOURA ";
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Button btnPedra;
        private Button btnPapel;
        private Button btnTesoura;
        private Label lblPC;
        private Label lblResultado;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
