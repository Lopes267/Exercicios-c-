namespace Calculo_desconto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Por favor, digite seu nome.", "Aviso");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Por favor, digite seu cargo.", "Aviso");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text) || !decimal.TryParse(textBox3.Text, out decimal salario))
            {
                MessageBox.Show("Por favor, digite um salário válido.", "Aviso");
                return;
            }

            
            string cargo = textBox2.Text.ToLower().Trim();

            
            decimal percentualDesconto = cargo switch
            {
                "gerente" => 0.10m,
                "supervisor" => 0.05m,
                "funcionario" => 0.02m,
                _ => 0m
            };

            if (percentualDesconto == 0)
            {
                MessageBox.Show("Cargo não reconhecido. Use: Gerente, Supervisor ou Funcionario.", "Erro");
                return;
            }

            
            decimal desconto = salario * percentualDesconto;
            decimal novoSalario = salario - desconto;

            
            label5.Text = $"R$ {novoSalario:F2}";
            label5.Visible = true;
        }
    }
}
