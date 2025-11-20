using AppComercial.Entidades.DTOs.Marca;
using AppComercial.Entidades.Entidades;
using AppComercial.Servicios.Interfaces;
using AppComercial.Windows.Helpers;
using AppComercial.Windows.Mapper;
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
    public partial class FrmMarcas : Form
    {
        private readonly IServicioMarca _servicioMarcas;
        private List<MarcaListDto> marcasListDto = [];
        public FrmMarcas(IServicioMarca servicioMarcas)
        {
            _servicioMarcas = servicioMarcas;
            InitializeComponent();
        }

        private void tsbCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmMarcas_Load(object sender, EventArgs e)
        {
            marcasListDto = _servicioMarcas.GetLista();
            GridHelper.MostrarDatosEnGrilla(marcasListDto, dgvDatos);
            txtCantidad.Text = marcasListDto.Count.ToString();
        }

        private void tsbBorrar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count == 0)
            {
                return;
            }
            var r = dgvDatos.SelectedRows[0];
            var marcaDto = (MarcaListDto)r.Tag;
            DialogResult dr = MessageBox.Show($"Desea borar la marca {marcaDto.Descripcion}?", "Confirmar Baja", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dr == DialogResult.No) return;
            try
            {
                if (_servicioMarcas.Borrar(marcaDto.MarcaId,out var errores))
                {
                    GridHelper.QuitarFila(r, dgvDatos);
                    MessageBox.Show("Marca dada de Baja");
                    int cantidad = marcasListDto.Count;
                    cantidad--;
                    txtCantidad.Text = cantidad.ToString();
                }
                else
                {
                    MessageBox.Show(errores.First(),"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void tsbNuevo_Click(object sender, EventArgs e)
        {
            var Fmr = new FrmMarcaAe();
            Fmr.Text = "Agregar Marca";

            Fmr.ShowDialog(this);
            MarcaEditDto marcaDto = Fmr.GetMarca();
            if (marcaDto != null)
            {
                if (_servicioMarcas.Guardar(marcaDto))
                {
                    MarcaListDto marcaListDto=MapperApp.MapearListEditDto(marcaDto);
                    var r = GridHelper.ConstruirFila(dgvDatos);
                    GridHelper.SetearFila(r, marcaListDto);
                    GridHelper.AgregarFila(r, dgvDatos);
                    MessageBox.Show("Marca agregada");
                    int cantidad = marcasListDto.Count;
                    cantidad++;
                    txtCantidad.Text = cantidad.ToString();
                }

            }
        }

        private void tsbEditar_Click(object sender, EventArgs e)
        {
            var Fmr = new FrmMarcaAe();
            Fmr.Text = "Editar Marca";
            if (dgvDatos.SelectedRows.Count == 0)
            {
                return;
            }
            var r = dgvDatos.SelectedRows[0];
            var marcaDto = (MarcaListDto)r.Tag;
            var marcaEditDto = _servicioMarcas.GetMarcaPorId(marcaDto.MarcaId);
            Fmr.SetMarca(marcaEditDto);
            Fmr.ShowDialog(this);
            var marcaEditadaDto = Fmr.GetMarca();
            if (_servicioMarcas.Guardar(marcaEditadaDto))
            {
                var marcaListDto=MapperApp.MapearListEditDto(marcaEditadaDto);
                MessageBox.Show("Marca Editada!!");
                GridHelper.SetearFila(r,marcaListDto);

            }
        }
    }
}
