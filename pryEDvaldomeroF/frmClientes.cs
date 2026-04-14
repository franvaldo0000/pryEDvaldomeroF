using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace pryEDvaldomeroF
{
    public partial class frmClientes : Form
    {
        public frmClientes()
        {
            InitializeComponent();
        }

        private void frmClientes_Load(object sender, EventArgs e)
        {

        }

        private void btnGrabar_Click_1(object sender, EventArgs e)
        {
            clsArchivoTexto objCliente = new clsArchivoTexto();
            objCliente.NombreArchivo = "Clientes.csv";
            objCliente.Grabar(lblCodigo.Text, lblNombre.Text, lblDeuda.Text);
            objCliente.Recorrer(dgvClientes);
        }
        private void btnGrabar_Click(object sender, EventArgs e)
        {
            clsArchivoTexto objArchivo = new clsArchivoTexto();
            objArchivo.NombreArchivo = "Clientes.csv";
            objArchivo.Grabar(lblCodigo.Text, lblNombre.Text, lblDeuda.Text);

            MessageBox.Show("Grabado!");
        }

        private void frmclientes_Load(object sender, EventArgs e)
        {
            clsArchivoTexto X = new clsArchivoTexto();
            X.NombreArchivo = "Clientes.CSV";
            if (File.Exists(X.NombreArchivo)) X.Recorrer(dgvClientes);
        }
        //preguntar si lo muevo arriva o lo dejo abajo
        private void FrmPOOClientes_Load(object sender, EventArgs e)
        {
            clsArchivoTexto X = new clsArchivoTexto();
            X.NombreArchivo = "Clientes.CSV";
            if (File.Exists(X.NombreArchivo))
                X.Recorrer(dgvClientes);
        }

    }
}
