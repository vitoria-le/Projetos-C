namespace joguinho

{


    public partial class Form1 : Form
    {

        int pontos = 0;
        int tempo = 30;
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timerJogo.Start();
        }

        private void btnClique_Click(object sender, EventArgs e)
        {
            pontos++;
            lblPontos.Text = "Pontos: " + pontos;

            // move o botão para posição aleatória
            int x = rnd.Next(0, this.Width - btnClique.Width);
            int y = rnd.Next(0, this.Height - btnClique.Height - 40);

            btnClique.Location = new Point(x, y);

        }

        private void timerJogo_Tick(object sender, EventArgs e)
        {
            tempo--;
            lblTempo.Text = "Tempo: " + tempo;

            if (tempo <= 0)
            {
                timerJogo.Stop();
                btnClique.Enabled = false;
                MessageBox.Show("Fim de jogo! Pontos: " + pontos);
            }
        }
    }
}
