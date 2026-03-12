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
    public partial class FormDivisas : Form
    {
        public FormDivisas()
        {
            InitializeComponent();
        }

        private void FormDivisas_Load(object sender, EventArgs e)
        {
            comorigen.Items.Add("DOP");
            comorigen.Items.Add("USD");
            comorigen.Items.Add("EUR");

            comdestino.Items.Add("DOP");
            comdestino.Items.Add("USD");
            comdestino.Items.Add("EUR");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double monto = Convert.ToDouble(txtmonto.Text);
            String origen = comorigen.Text;
            String destino = comdestino.Text;

            double resultado = monto;
            if (origen == "USD" && destino == "DOP")
                resultado = monto * 59;

            else if (origen == "DOP" && destino == "USD")
                resultado = monto / 59;

            else if (origen == "EUR" && destino == "DOP")
                resultado = monto * 65;

            else if (origen == "DOP" && destino == "EUR")
                resultado = monto / 65;

            else if (origen == destino)
                resultado = monto;

            lblresultado.Text = resultado.ToString("0.00");

        }
    }
}
