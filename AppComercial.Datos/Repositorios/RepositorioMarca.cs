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
    public class RepositorioMarca : IRepositorioMarca
    {
        private readonly ComercialDbContext _context;
        
        public RepositorioMarca(ComercialDbContext context)
        {
            _context = context;
        }
        public void Agregar(Marca marca)
        {
            _context.Marcas.Add(marca);
            _context.SaveChanges();
        }

        public void Borrar(int id)
        {
            var marcaInDb= GetMarcaPorId(id);
            if (marcaInDb==null)
            {
                throw new Exception("Marca inexistente...");
            }
            _context.Marcas.Remove(marcaInDb);
            _context.SaveChanges();
        }

        public void Editar(Marca marca)
        {
            var marcaInDb = GetMarcaPorId(marca.MarcaId);
            if (marcaInDb==null)
            {
                throw new Exception("Marca inexistente...");
            }
            marcaInDb.Descripcion = marca.Descripcion;
            _context.Entry(marcaInDb).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public bool EstaRelacionado(int marcaId)
        {
            return _context.Productos.Any(p => p.MarcaId == marcaId);
        }

        public bool Existe(Marca marca)
        {
            if (marca.MarcaId==0)
            {
                return _context.Marcas.Any(m => m.Descripcion == marca.Descripcion);
            }
            return _context.Marcas.Any(m => m.Descripcion == marca.Descripcion && m.MarcaId != marca.MarcaId);
        }

        public List<Marca> GetLista(string? TxtFiltro=null)
        {
            if (!string.IsNullOrEmpty(TxtFiltro))
            {
                return _context.Marcas
                    .Where(m => m.Descripcion.Contains(TxtFiltro))
                    .OrderBy(m => m.Descripcion)
                    .AsNoTracking()
                    .ToList();
            }
            else
            {
                return _context.Marcas.OrderBy(m => m.Descripcion).AsNoTracking().ToList();
            }
        }

        public Marca GetMarcaPorId(int id)
        {
            return _context.Marcas.Where(m=>m.MarcaId==id).AsNoTracking().FirstOrDefault()!;
        }
    }
}
