namespace Calculo_de_aumento_variavel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (button1.Text == "Calcular") ;
            {
                double salario = Convert.ToDouble(textBox1.Text);
                double aumento = Convert.ToDouble(textBox2.Text);
                aumento = (aumento / 100) * salario;


                double novoSalario = salario + aumento;
                label3.Visible = true;
                label3.Text = $"Novo Salário: {novoSalario:C}";
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
