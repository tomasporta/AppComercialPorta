using AppComercial.Datos.Interfaces;
using AppComercial.Entidades.DTOs.Producto;
using AppComercial.Entidades.Entidades;
using AppComercial.Servicios.Interfaces;
using AppComercial.Windows.Mapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppComercial.Servicios.Servicios
{
    public class ServicioProducto : IServicioProducto
    {
        private readonly IRepositorioProducto? _repositorioProducto;

        public ServicioProducto(IRepositorioProducto? repositorioProducto)
        {
            _repositorioProducto = repositorioProducto;
        }

        public void Borrar(int id)
        {
            _repositorioProducto!.Borrar(id);
        }

        public List<ProductoListDto> GetLista(string? TextoFiltro = null, int? marcaId = null)
        {
            var productos= _repositorioProducto!.GetLista(TextoFiltro, marcaId);
            return MapperApp.MapperListaProductoListDto(productos);
        }

        public Producto GetProductoPorId(int id)
        {
            return _repositorioProducto!.GetProductoPorId(id);
        }

        public bool Guardar(Producto producto)
        {
            if (_repositorioProducto!.Existe(producto))
            {
                return false;
            }
            else if (producto.ProductoId != 0)
            {
                _repositorioProducto.Editar(producto);
                return true;
            }
            else
            {
                _repositorioProducto.Agregar(producto);
                return true;
            }
        }
    }
}
