using AppComercial.Entidades.DTOs.Marca;
using AppComercial.Entidades.DTOs.Producto;
using AppComercial.Servicios.Interfaces;
using AppComercial.Windows.Helpers;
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
    public partial class FrmProductos : Form
    {
        private IServicioMarca _servicioMarcas;
        private IServicioProducto _servicioProductos;
        private List<ProductoListDto> productosListDto = new();
        public FrmProductos(IServicioProducto servicioProductos, IServicioMarca servicioMarcas)
        {
            _servicioProductos = servicioProductos;
            _servicioMarcas = servicioMarcas;
            InitializeComponent();
        }

        private void tsbCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmProductos_Load(object sender, EventArgs e)
        {
            productosListDto = _servicioProductos.GetLista();
            GridHelper.MostrarDatosEnGrilla(productosListDto, dgvDatos);
            txtCantidadTotal.Text = productosListDto.Count.ToString();
        }

        private void tsbEditar_Click(object sender, EventArgs e)
        {
            var frm = new FrmFiltro();
            frm.ShowDialog();
            var textoFiltro = frm.GetTextoFiltro();
            var productosFiltro = _servicioProductos.GetLista(textoFiltro);
            GridHelper.MostrarDatosEnGrilla(productosFiltro, dgvDatos);
            txtCantidadTotal.Text = productosFiltro.Count.ToString();
        }

        private void tsbActualizar_Click(object sender, EventArgs e)
        {
            productosListDto= _servicioProductos.GetLista();
            GridHelper.MostrarDatosEnGrilla(productosListDto, dgvDatos);
            txtCantidadTotal.Text = productosListDto.Count.ToString();
        }
    }
}
