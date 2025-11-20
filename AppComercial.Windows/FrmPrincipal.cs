using AppComercial.Servicios.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppComercial.Windows
{
    public partial class FrmPrincipal : Form
    {
        private readonly IServicioMarca _servicioMarcas;
        private readonly IServicioProducto _servicioProductos;
        public FrmPrincipal(IServicioMarca servicioMarcas, IServicioProducto servicioProductos)
        {
            _servicioMarcas = servicioMarcas;
            _servicioProductos = servicioProductos;
            InitializeComponent();
        }

        private void btnMarcas_Click(object sender, EventArgs e)
        {
            var Frm = new FrmMarcas(_servicioMarcas);
            Frm.ShowDialog(this);
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            var Frm = new FrmProductos(_servicioProductos, _servicioMarcas);
            Frm.ShowDialog(this);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
