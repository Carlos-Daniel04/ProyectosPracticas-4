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
    public partial class FormPersonas : Form
    {
        public FormPersonas()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(txtnombre.Text, txtapellido.Text, txtedad.Text, txttelefono.Text, txtcorreo.Text, txtdireccion.Text, txtciudad.Text
                , txtpais.Text, comsexo.Text, comestado.Text, txtprofecion.Text, txtid.Text);
        }
    }
}
