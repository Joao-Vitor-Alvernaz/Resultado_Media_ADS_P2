using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ResultadoMedia.Forms
{
    public partial class FormSimularMedia : Form
    {
        public FormSimularMedia()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text;
            double nota1 = Convert.ToDouble(txtNota1.Text);
            double nota2 = Convert.ToDouble(txtNota2.Text);

            if (nota1 > 100 || nota1 < 0)
            {
                MessageBox.Show("Nota do 1º Bimestre preenchida incorretamente", "IFRO/ADS", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            else
                if (nota2 < 0 || nota2 > 100)
            {
                MessageBox.Show("Nota do 2º Bimestres preenchida incorretamente", "IFRO/ADS", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

            }
            else
            {
                double media = (nota1 + nota2) / 2;
                if (media >= 60)
                {
                    MessageBox.Show($"{nome}, você foi aprovado", "IF/ADS",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"{nome}, você não foi aprovado", "ADS/IFRO",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void btNovo_Click(object sender, EventArgs e)
        {
            txtNome.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNome.Select();
        }
    }
}
