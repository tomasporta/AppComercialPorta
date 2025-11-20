using AppComercial.Datos.Interfaces;
using AppComercial.Entidades.DTOs.Marca;
using AppComercial.Entidades.Entidades;
using AppComercial.Servicios.Interfaces;
using AppComercial.Windows.Mapper;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AppComercial.Servicios.Servicios
{
    public class ServicioMarca : IServicioMarca
    {
        private readonly IRepositorioMarca _repositorioMarca;
        public ServicioMarca(IRepositorioMarca repositorioMarca)
        {
            _repositorioMarca = repositorioMarca;
        }
        public bool Borrar(int id, out List<string> errores)
        {
            errores = new List<string>();
            if (_repositorioMarca.EstaRelacionado(id))
            {
                errores.Add("Marca relacionada con productos, no se puede borrar");
                return false;
            }
            _repositorioMarca!.Borrar(id);
            return true;
        }
        public List<MarcaListDto> GetLista(string? TextoFiltro = null)
        {
            var marcas = _repositorioMarca.GetLista(TextoFiltro);
            return MapperApp.MapperListaMarcaListDto(marcas);
        }

        public MarcaEditDto GetMarcaPorId(int id)
        {
            var marcaDto = _repositorioMarca.GetMarcaPorId(id);
            return MapperApp.MapperMarcaEdit(marcaDto);
        }

        public bool Guardar(MarcaEditDto marcaEdit)
        {
            var marca = MapperApp.MapperMarca(marcaEdit);
            if (_repositorioMarca.Existe(marca))
            {
                return false;
            }
            else if (marca.MarcaId != 0)
            {
                _repositorioMarca.Editar(marca);
                return true;
            }
            else
            {
                _repositorioMarca.Agregar(marca);
                marcaEdit.MarcaId = marca.MarcaId;
                return true;
            }
        }
    }
}
