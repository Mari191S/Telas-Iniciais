using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dinossauros;

namespace Tela_Inicio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Botao_Jogar_Click(object sender, EventArgs e)
        {
            Selecionar_Dinossauros novoForm = new Selecionar_Dinossauros();

            this.Hide();

            novoForm.ShowDialog();
        }
    }
}
