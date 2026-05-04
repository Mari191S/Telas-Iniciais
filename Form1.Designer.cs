namespace Tela_Inicio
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
            this.btn_Botao_Jogar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_Botao_Jogar
            // 
            this.btn_Botao_Jogar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_Botao_Jogar.BackColor = System.Drawing.Color.White;
            this.btn_Botao_Jogar.Font = new System.Drawing.Font("Calibri", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Botao_Jogar.Location = new System.Drawing.Point(52, 243);
            this.btn_Botao_Jogar.Name = "btn_Botao_Jogar";
            this.btn_Botao_Jogar.Size = new System.Drawing.Size(115, 58);
            this.btn_Botao_Jogar.TabIndex = 0;
            this.btn_Botao_Jogar.Text = "Jogar";
            this.btn_Botao_Jogar.UseVisualStyleBackColor = false;
            this.btn_Botao_Jogar.Click += new System.EventHandler(this.btn_Botao_Jogar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Tela_Inicio.Properties.Resources.Capa_Extintos;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(747, 325);
            this.Controls.Add(this.btn_Botao_Jogar);
            this.DoubleBuffered = true;
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_Botao_Jogar;
    }
}

