namespace livre
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void Jogar(string jogador)
        {
            // Escolha aleatória do computador
            string[] opcoes = { "Pedra", "Papel", "Tesoura" };
            string pc = opcoes[rnd.Next(3)];

            // Mostra jogada do computador
            lblPC.Text = "Computador jogou: " + pc;

            string resultado = "";

            // Regras do jogo
            if (jogador == pc)
            {
                resultado = "Empate!";
            }
            else if (
                (jogador == "Pedra" && pc == "Tesoura") ||
                (jogador == "Papel" && pc == "Pedra") ||
                (jogador == "Tesoura" && pc == "Papel")
            )
            {
                resultado = "Você venceu!";
            }
            else
            {
                // DERROTA
                var pergunta = MessageBox.Show(
                    "Você perdeu!\nDeseja revanche?",
                    "Revanchinha?",
                    MessageBoxButtons.YesNo
                );

                if (pergunta == DialogResult.Yes)
                {
                    lblResultado.Text = "Nova rodada!";
                    lblPC.Text = "";
                    return;
                }
                else
                {
                    lblResultado.Text = "Fim de jogo!";
                    return;
                }
            }

            lblResultado.Text = resultado;
        }

        private void btnPedra_Click(object sender, EventArgs e)
        {
            Jogar("Pedra");
        }

        private void btnPapel_Click(object sender, EventArgs e)
        {
            Jogar("Papel");
        }

        private void btnTesoura_Click(object sender, EventArgs e)
        {
            Jogar("Tesoura");
        }

        private void lblResultado_Click(object sender, EventArgs e)
        {

        }

        private void lblPC_Click(object sender, EventArgs e)
        {

        }
    }
}
