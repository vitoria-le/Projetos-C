namespace joguinho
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
            components = new System.ComponentModel.Container();
            btnClique = new Button();
            lblPontos = new Label();
            lblTempo = new Label();
            timerJogo = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // btnClique
            // 
            btnClique.Location = new Point(315, 174);
            btnClique.Name = "btnClique";
            btnClique.Size = new Size(112, 34);
            btnClique.TabIndex = 0;
            btnClique.Text = "Clique";
            btnClique.UseVisualStyleBackColor = true;
            btnClique.Click += btnClique_Click;
            // 
            // lblPontos
            // 
            lblPontos.AutoSize = true;
            lblPontos.Location = new Point(69, 303);
            lblPontos.Name = "lblPontos";
            lblPontos.Size = new Size(86, 25);
            lblPontos.TabIndex = 1;
            lblPontos.Text = "Pontos: 0";
            // 
            // lblTempo
            // 
            lblTempo.AutoSize = true;
            lblTempo.Location = new Point(69, 339);
            lblTempo.Name = "lblTempo";
            lblTempo.Size = new Size(95, 25);
            lblTempo.TabIndex = 2;
            lblTempo.Text = "Tempo: 30";
            // 
            // timerJogo
            // 
            timerJogo.Interval = 1000;
            timerJogo.Tick += timerJogo_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(746, 450);
            Controls.Add(lblTempo);
            Controls.Add(lblPontos);
            Controls.Add(btnClique);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CLIQUE RAPIDO ";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClique;
        private Label lblPontos;
        private Label lblTempo;
        private System.Windows.Forms.Timer timerJogo;
    }
}
