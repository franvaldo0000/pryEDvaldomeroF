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
    public partial class frmAlumnos : Form
    {
        public frmAlumnos()
        {
            InitializeComponent();
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            clsArchivoTexto objAlumnos = new clsArchivoTexto();
            objAlumnos.NombreArchivo = "Clientes.csv";
            objAlumnos.Grabar(lblCodigo.Text, lblNombre.Text, lblCarrera.Text);
            objAlumnos.Recorrer(dgvAlumnos);
        }
        private void btnGrabar_Click1(object sender, EventArgs e)
        {
            clsArchivoTexto objArchivo = new clsArchivoTexto();
            objArchivo.NombreArchivo = "Alumnos.csv";
            objArchivo.Grabar(lblCodigo.Text, lblNombre.Text, lblCarrera.Text);

            MessageBox.Show("Grabado!");
        }

        private void frmAlumnos_Load(object sender, EventArgs e)
        {
            clsArchivoTexto X = new clsArchivoTexto();
            X.NombreArchivo = "Alumnos.CSV";
            if (File.Exists(X.NombreArchivo)) X.Recorrer(dgvAlumnos);

        }

        private void dgvAlumnos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void FrmPOOAlumnos_Load(object sender, EventArgs e)
        {
            clsArchivoTexto X = new clsArchivoTexto();
            X.NombreArchivo = "Alumnos.CSV";
            if (File.Exists(X.NombreArchivo))
                X.Recorrer(dgvAlumnos);
        }

    }
}
