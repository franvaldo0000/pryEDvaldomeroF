using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryEDvaldomeroF
{
    public partial class fmrColores : Form
    {
        public fmrColores()
        {
            InitializeComponent();
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            clsArchivoTexto x = new clsArchivoTexto();
            x.NombreArchivo = "Colores.csv";
            x.Grabar(txtColor.Text); // Suponiendo que el control de entrada se llama txtColor
            x.Recorrer(lstColores);

            MessageBox.Show("Dato Grabado!");

        }

        private void fmrColores_Load(object sender, EventArgs e)
        {

        }

        private void Listar_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
