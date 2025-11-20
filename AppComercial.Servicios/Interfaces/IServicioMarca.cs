using AppComercial.Entidades.DTOs.Marca;
using AppComercial.Entidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppComercial.Servicios.Interfaces
{
    public interface IServicioMarca
    {
        public List<MarcaListDto> GetLista(string? TextoFiltro = null);
        public MarcaEditDto GetMarcaPorId(int id);
        public bool Guardar(MarcaEditDto marca);
        public bool Borrar(int id, out List<string> errores);
    }
}
