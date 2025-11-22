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
    public partial class FormVerificarMediaExameFinal : Form
    {
        public FormVerificarMediaExameFinal()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtMediaFinal.Clear();
            txtExameFinal.Clear();
            txtNome.Clear();
            txtNome.Select();
        }

        private void btCalcular_Click(object sender, EventArgs e)
        {
            double mediaFinal, notaExameFinal, mediaExame;
            string nome;

            mediaFinal = Convert.ToDouble(txtMediaFinal.Text);
            notaExameFinal = Convert.ToDouble(txtExameFinal.Text);
            nome = txtNome.Text;

            mediaExame = ((6 * mediaFinal) + (4 * notaExameFinal)) / 10;

            if(mediaFinal > 100 || mediaFinal < 0 || notaExameFinal > 100 || notaExameFinal < 0)
            {
                MessageBox.Show($"Insíra notas válidas", "ADS/JIPA",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                if (mediaFinal >= 60)
            {
                MessageBox.Show($"{nome}! Você foi aprovado(a)", "ADS/JIPA",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                if (mediaExame >= 50)
                {
                    MessageBox.Show($"{nome}! Você foi aprovado(a)", "ADS/JIPA",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"{nome}! Você não foi aprovado(a)", "ADS/JIPA",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
