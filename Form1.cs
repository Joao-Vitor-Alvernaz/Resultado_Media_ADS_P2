using ResultadoMedia.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ResultadoMedia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btSimularMedia_Click(object sender, EventArgs e)
        {
            FormSimularMedia form = new FormSimularMedia();
            form.ShowDialog();
        }

        private void btNotaMinimaExame_Click(object sender, EventArgs e)
        {
            FormNotaMinimaExame form = new FormNotaMinimaExame();
            form.ShowDialog();
        }

        private void btVerificarMediaExameFinal_Click(object sender, EventArgs e)
        {
            FormVerificarMediaExameFinal form = new FormVerificarMediaExameFinal();
            form.ShowDialog();
        }
    }
}
