using AppComercial.Entidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppComercial.Datos.Interfaces
{
    public interface IRepositorioMarca
    {
        public List<Marca> GetLista(string? TextoFiltro=null);
        public Marca GetMarcaPorId(int id);
        public void Agregar(Marca marca);
        public void Editar(Marca marca);
        public void Borrar(int id);
        public bool EstaRelacionado(int marcaId);
        public bool Existe(Marca marca);
    }
}
