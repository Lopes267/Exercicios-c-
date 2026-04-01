namespace Codigo_percentual
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int codigo;
            double salario, percentual = 0, aumento = 0, novoSalario = 0;
            string cargo = "";
            string percentualTexto = "";

            if (!int.TryParse(textBox1.Text, out codigo) || !double.TryParse(textBox2.Text, out salario))
            {
                MessageBox.Show("Digite valores válidos!");
                return;
            }

            switch (codigo)
            {
                case 1:
                    cargo = "Escriturário";
                    percentual = 0.5;
                    percentualTexto = "50%";
                    break;
                case 2:
                    cargo = "Secretário";
                    percentual = 0.35;
                    percentualTexto = "35%";
                    break;
                case 3:
                    cargo = "Caixa";
                    percentual = 0.2;
                    percentualTexto = "20%";
                    break;
                case 4:
                    cargo = "Gerente";
                    percentual = 0.1;
                    percentualTexto = "10%";
                    break;
                case 5:
                    cargo = "Diretor";
                    percentual = 0;
                    percentualTexto = "Não tem aumento";
                    break;
                default:
                    MessageBox.Show("Código inválido!");
                    return;
            }

            label8.Text = cargo;
            label7.Text = percentualTexto;

            if (codigo == 5)
            {
                label9.Text = salario.ToString("C");
            }
            else
            {
                aumento = salario * percentual;
                novoSalario = salario + aumento;
                label9.Text = novoSalario.ToString("C");
            }
        }
    }
}
