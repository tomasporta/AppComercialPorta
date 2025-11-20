using AppComercial.Entidades.DTOs.Marca;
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
    public partial class FrmMarcaAe : Form
    {
        MarcaEditDto marcaEditDto;
        public FrmMarcaAe()
        {
            InitializeComponent();
        }

        internal MarcaEditDto GetMarca()
        {
            return marcaEditDto;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ValidarDatos())
            {
                if (marcaEditDto == null)
                {
                    marcaEditDto = new MarcaEditDto();
                }
                marcaEditDto.Descripcion = txtMarca.Text;
                DialogResult = DialogResult.OK;
            }
        }
        private void FrmMarcaAe_Load(object sender, EventArgs e)
        {
            if (marcaEditDto != null)
            {
                txtMarca.Text = marcaEditDto.Descripcion;
            }
        }
        internal void SetMarca(MarcaEditDto marcaEditDto)
        {
            this.marcaEditDto = marcaEditDto;
        }
        private bool ValidarDatos()
        {
            errorProvider1.Clear();
            if (string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                errorProvider1.SetError(txtMarca, "Debe ingresar una marca!!");
                return false;
            }
            return true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
