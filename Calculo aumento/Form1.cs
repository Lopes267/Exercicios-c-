using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculo_aumento
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (button1.Text == "Calcular aumento")
            {
                
                if (double.TryParse(textBox1.Text, out double salario))
                {
                    double aumento = salario * 0.25; 
                    double novoSalario = salario + aumento;
                    label2.Visible = true;

                    label2.Text = "O novo salário é: " + novoSalario.ToString("C");
                    button1.Text = "Limpar";
                }
                else
                {
                    label2.Text = "Por favor, digite um valor válido.";
                }
            }
            else
            {
                textBox1.Clear();
                label2.Text = "";
                button1.Text = "Calcular aumento";
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
    
}
