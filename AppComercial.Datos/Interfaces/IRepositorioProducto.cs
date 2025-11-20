using AppComercial.Entidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppComercial.Datos.Interfaces
{
    public interface IRepositorioProducto
    {
        public List<Producto> GetLista(string? TextoFiltro = null, int? marcaId=null);
        public Producto GetProductoPorId(int id);
        public void Agregar(Producto producto);
        public void Editar(Producto producto);
        public void Borrar(int id);
        public bool Existe(Producto producto);
    }
}
