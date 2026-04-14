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
    public partial class fmrDatosDesarrollador : Form
    {
        public fmrDatosDesarrollador()
        {
            InitializeComponent();
        }
        private void btnsalirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void datosDelDesarrolladorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmrDatosDesarrollador x = new fmrDatosDesarrollador();
            x.ShowDialog();
        }
        private void fmrdatosdesarrollador_Load(object sender, EventArgs e)
        {

        }
    }
}
