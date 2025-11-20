using AppComercial.Entidades.DTOs.Marca;
using AppComercial.Servicios.Interfaces;
using AppComercial.Windows.Helpers;
using AppComercial.Windows.Mapper;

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
            txtCantidadTotal.Text = marcasListDto.Count.ToString();
        }

        private void tsbBorrar_Click(object sender, EventArgs e)
        {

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
                    MarcaListDto marcaListDto = MapperApp.MapearListEditDto(marcaDto);
                    var r = GridHelper.ConstruirFila(dgvDatos);
                    GridHelper.SetearFila(r, marcaListDto);
                    GridHelper.AgregarFila(r, dgvDatos);
                    MessageBox.Show("Marca agregada");
                    int cantidad = marcasListDto.Count;
                    cantidad++;
                    txtCantidadTotal.Text = cantidad.ToString();
                }

            }
        }

        private void tsbEditar_Click(object sender, EventArgs e)
        {


        }
    }
}
