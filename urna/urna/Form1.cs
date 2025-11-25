namespace urna
{
    public partial class Form1 : Form
    {
        List<string> votos = new List<string>();

        public Form1()
        {


            InitializeComponent();
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            txtNumero.Text += "2";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            txtNumero.Text += "5";
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            txtNumero.Text += "1";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            txtNumero.Text += "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            txtNumero.Text += "4";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            txtNumero.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            txtNumero.Text += "7";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            txtNumero.Text += "9";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            txtNumero.Text += "0";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            txtNumero.Text += "8";
        }

        private void btnCorrige_Click(object sender, EventArgs e)
        {
            txtNumero.Clear();
        }

        private void btnBranco_Click(object sender, EventArgs e)
        {
            votos.Add("Voto BRANCO");
            MessageBox.Show("Voto em BRANCO confirmado!");
            txtNumero.Clear();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (txtNumero.Text == "")
            {
                MessageBox.Show("Digite um número antes de confirmar!");
                return;
            }

            if (txtNumero.Text == "13")
            {
                MessageBox.Show("Este número é inválido para votação!fazueli");
                txtNumero.Clear();
                return;
            }

            votos.Add("Voto: " + txtNumero.Text);
            MessageBox.Show("Voto " + txtNumero.Text + " confirmado!");

            txtNumero.Clear();
        }

        private void btnresultado_Click(object sender, EventArgs e)
        {
            string lista = "";

            foreach (var v in votos)
                lista += v + "\n";

            MessageBox.Show(lista, "Total de votos");
        }
    }
}
