namespace Media_notas1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (decimal.TryParse(textBox1.Text, out decimal salario))
            {
                decimal novoSalario;

                
                if (salario > 2000)
                {
                    novoSalario = salario - 100;
                    label3.Visible = true;
                }

                
                else
                {
                    novoSalario = salario - 50;
                    label3.Visible = true;
                }

               
                label3.Text = novoSalario.ToString("C");
            }
            else
            {
                MessageBox.Show("Por favor, digite um valor numérico válido!");
            }
        }
    }
}