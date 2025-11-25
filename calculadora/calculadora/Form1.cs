namespace calculadora
{
    public partial class Form1 : Form
    {
        decimal valor1 = 0;
        decimal valor2 = 0;
        string operacao = "";
        public Form1()
        {
            InitializeComponent();
        }

     
        
        private void btn0_Click(object sender, EventArgs e)

        {


            txtResultado.Text += "0";

        }



        private void btn3_Click(object sender, EventArgs e)
        {


            txtResultado.Text += "3";

        }

        private void btn4_Click(object sender, EventArgs e)
        {


            txtResultado.Text += "4";

        }

        private void btn5_Click(object sender, EventArgs e)
        {

            txtResultado.Text += "5";

        }

        private void btn6_Click(object sender, EventArgs e)
        {


            txtResultado.Text += "6";

        }

        private void btn8_Click(object sender, EventArgs e)
        {


            txtResultado.Text += "8";

        }

        private void btn9_Click(object sender, EventArgs e)
        {


            txtResultado.Text += "9";

        }

        private void btnMais_Click(object sender, EventArgs e)
        {


            valor1 = decimal.Parse(txtResultado.Text);
            txtResultado.Clear();
            operacao = "+";
        }

        private void btnMenos_Click(object sender, EventArgs e)
        {


            valor1 = decimal.Parse(txtResultado.Text);
            txtResultado.Clear();
            operacao = "-";
        }

        private void btnVezes_Click(object sender, EventArgs e)
        {


            valor1 = decimal.Parse(txtResultado.Text);
            txtResultado.Clear();
            operacao = "*";
        }

        private void btnDividir_Click(object sender, EventArgs e)
        {


            valor1 = decimal.Parse(txtResultado.Text);
            txtResultado.Clear();
            operacao = "/";
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {


            valor2 = decimal.Parse(txtResultado.Text);

            switch (operacao)
            {
                case "+":
                    txtResultado.Text = (valor1 + valor2).ToString();
                    break;

                case "-":
                    txtResultado.Text = (valor1 - valor2).ToString();
                    break;

                case "*":
                    txtResultado.Text = (valor1 * valor2).ToString();
                    break;

                case "/":
                    if (valor2 == 0)
                        MessageBox.Show("Não é possível dividir por zero!");
                    else
                        txtResultado.Text = (valor1 / valor2).ToString();
                    break;
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {


            txtResultado.Text += "2";

        }

        private void btn1_Click(object sender, EventArgs e)
        {


            txtResultado.Text += "1";

        }

        private void btn7_Click(object sender, EventArgs e)
        {


            txtResultado.Text += "7";

        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {


            txtResultado.Clear();
            valor1 = valor2 = 0;
            operacao = "";


        }
    }
}
