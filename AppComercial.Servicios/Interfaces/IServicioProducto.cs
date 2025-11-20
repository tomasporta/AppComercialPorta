using AppComercial.Entidades.DTOs.Producto;
using AppComercial.Entidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppComercial.Servicios.Interfaces
{
    public interface IServicioProducto
    {
        public List<ProductoListDto> GetLista(string? TextoFiltro = null, int? marcaId = null);
        public Producto GetProductoPorId(int id);
        public bool Guardar(Producto producto);
        public void Borrar(int id);
    }
}
