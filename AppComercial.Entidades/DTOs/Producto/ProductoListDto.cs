using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppComercial.Entidades.DTOs.Producto
{
    public class ProductoListDto
    {
        public int ProductoId { get; set; }
        public string NombreMarca { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }

    }
}
