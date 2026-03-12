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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void registroDePersonasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is FormPersonas)
                {
                    f.Activate();
                    return;
                }
            }
            FormPersonas formPersonas = new FormPersonas();
            formPersonas.MdiParent = this;
            formPersonas.Show();
        }

        private void conversorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach(Form f in Application.OpenForms)
            {
                if (f is FormDivisas)
                {
                    f.Activate();
                    return;
                }
            }
            FormDivisas formDivisas = new FormDivisas();
            formDivisas.MdiParent = this;
            formDivisas.Show();
        }

        private void fibonacciToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is FormFibonacci)
                {
                    f.Activate();
                    return;
                }
            }
            FormFibonacci formFibonacci = new FormFibonacci();
            formFibonacci.MdiParent = this;
            formFibonacci.Show();
        }

    }
}
