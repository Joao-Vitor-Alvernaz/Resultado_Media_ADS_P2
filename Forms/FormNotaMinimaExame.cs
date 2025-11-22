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
    public partial class FormNotaMinimaExame : Form
    {
        public FormNotaMinimaExame()
        {
            InitializeComponent();
        }

        private void btCalcular_Click(object sender, EventArgs e)
        {
            double mediaFinal;
            mediaFinal = Convert.ToDouble(txtMediaFinal.Text);

            if(mediaFinal > 100 || mediaFinal < 0)
            {
                MessageBox.Show("Insíra uma nota válida", "ADS/JIPA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                if(mediaFinal >= 60)
            {
                MessageBox.Show("O acadêmico ja foi aprovado", "ADS/JIPA", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                double npex = (500 - (6 * mediaFinal)) / 4;
                MessageBox.Show($"O Acadêmico precisa de {npex} pontos para aprovação",
                    "ADS/JIPA", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }   
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtMediaFinal.Clear();
            txtMediaFinal.Select();
        }
    }
}
