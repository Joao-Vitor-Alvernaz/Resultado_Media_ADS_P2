namespace ResultadoMedia
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btSimularMedia = new System.Windows.Forms.Button();
            this.btNotaMinimaExame = new System.Windows.Forms.Button();
            this.btVerificarMediaExameFinal = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btSimularMedia
            // 
            this.btSimularMedia.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSimularMedia.Location = new System.Drawing.Point(260, 131);
            this.btSimularMedia.Name = "btSimularMedia";
            this.btSimularMedia.Size = new System.Drawing.Size(315, 48);
            this.btSimularMedia.TabIndex = 0;
            this.btSimularMedia.Text = "Simular Média";
            this.btSimularMedia.UseVisualStyleBackColor = true;
            this.btSimularMedia.Click += new System.EventHandler(this.btSimularMedia_Click);
            // 
            // btNotaMinimaExame
            // 
            this.btNotaMinimaExame.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btNotaMinimaExame.Location = new System.Drawing.Point(260, 196);
            this.btNotaMinimaExame.Name = "btNotaMinimaExame";
            this.btNotaMinimaExame.Size = new System.Drawing.Size(315, 70);
            this.btNotaMinimaExame.TabIndex = 1;
            this.btNotaMinimaExame.Text = "Nota minima para \r\nser aprovado";
            this.btNotaMinimaExame.UseVisualStyleBackColor = true;
            this.btNotaMinimaExame.Click += new System.EventHandler(this.btNotaMinimaExame_Click);
            // 
            // btVerificarMediaExameFinal
            // 
            this.btVerificarMediaExameFinal.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btVerificarMediaExameFinal.Location = new System.Drawing.Point(260, 294);
            this.btVerificarMediaExameFinal.Name = "btVerificarMediaExameFinal";
            this.btVerificarMediaExameFinal.Size = new System.Drawing.Size(315, 90);
            this.btVerificarMediaExameFinal.TabIndex = 2;
            this.btVerificarMediaExameFinal.Text = "Verificar a média final\r\napós a média do exame final\r\n";
            this.btVerificarMediaExameFinal.UseVisualStyleBackColor = true;
            this.btVerificarMediaExameFinal.Click += new System.EventHandler(this.btVerificarMediaExameFinal_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(776, 43);
            this.label1.TabIndex = 3;
            this.label1.Text = "MENU";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btVerificarMediaExameFinal);
            this.Controls.Add(this.btNotaMinimaExame);
            this.Controls.Add(this.btSimularMedia);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btSimularMedia;
        private System.Windows.Forms.Button btNotaMinimaExame;
        private System.Windows.Forms.Button btVerificarMediaExameFinal;
        private System.Windows.Forms.Label label1;
    }
}

