using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace desvio_condicional
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult DialogResult = MessageBox.Show("Tem certeza que deseja sair?", "Atenção!", MessageBoxButtons.YesNo);

            if (DialogResult == DialogResult.Yes) {
                Application.Exit();
            } else {
                //Não faz nada
            }
        }
    }
}
