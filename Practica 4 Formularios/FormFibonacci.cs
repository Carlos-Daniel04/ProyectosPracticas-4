using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practica_4_Formularios
{
    public partial class FormFibonacci : Form
    {
        public FormFibonacci()
        {
            InitializeComponent();
        }

        private void btngenerar_Click(object sender, EventArgs e)
        {
            int limite = Convert.ToInt32(txtlimite.Text);
            int a = 0;
            int b = 1;

            txtresultado.Clear();

            while (a <= limite)
            {
                txtresultado.AppendText(a + " ");

                int temp = a + b;
                a = b;
                b = temp;
            }
        }
    }
}
