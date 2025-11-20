using AppComercial.Datos.Interfaces;
using AppComercial.Entidades.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppComercial.Datos.Repositorios
{
    public class RepositorioProducto:IRepositorioProducto
    {
        private readonly ComercialDbContext _context;
        public RepositorioProducto(ComercialDbContext context)
        {
            _context = context;
        }

        public void Agregar(Producto producto)
        {
            _context.Productos.Add(producto);
            _context.SaveChanges();
        }

        public void Borrar(int id)
        {
            var productoInDb = GetProductoPorId(id);
            if (productoInDb == null)
            {
                throw new Exception("Producto inexistente...");
            }
            _context.Productos.Remove(productoInDb);
            _context.SaveChanges();
        }

        public void Editar(Producto producto)
        {
            var productoInDb = GetProductoPorId(producto.ProductoId);
            if (productoInDb == null)
            {
                throw new Exception("Producto inexistente...");
            }
            productoInDb.Descripcion = producto.Descripcion;
            productoInDb.MarcaId = producto.MarcaId;
            productoInDb.PrecioCompra = producto.PrecioCompra;
            productoInDb.PrecioVenta = producto.PrecioVenta;
            _context.SaveChanges();
        }

        public bool Existe(Producto producto)
        {
            if (producto.ProductoId == 0)
            {
                return _context.Productos.Any(p => p.Descripcion == producto.Descripcion);
            }
            return _context.Productos.Any(p => p.Descripcion == producto.Descripcion && p.ProductoId != producto.ProductoId);
        }

        public List<Producto> GetLista(string? TextoFiltro = null, int? marcaId = null)
        {
            if (string.IsNullOrEmpty(TextoFiltro) && marcaId == null)
            {
                return _context.Productos.Include(p=>p.Marca).OrderBy(p => p.Descripcion).AsNoTracking().ToList();
            }
            else if (marcaId != null)
            {
                return _context.Productos.Include(p=>p.Marca)
                    .Where(p => p.MarcaId == marcaId)
                    .OrderBy(p => p.Descripcion).AsNoTracking()
                    .ToList();
            }
            else
            {
                return _context.Productos.Include(p=>p.Marca)
                    .Where(p => p.Marca.Descripcion.Contains(TextoFiltro!))
                    .OrderBy(p => p.Descripcion).AsNoTracking()
                    .ToList();
            }
        }

        public Producto GetProductoPorId(int id)
        {
            return _context.Productos.Where(p=>p.ProductoId==id).AsNoTracking().FirstOrDefault()!;
        }
    }
}
