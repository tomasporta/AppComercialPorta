using AppComercial.Entidades.DTOs.Marca;
using AppComercial.Entidades.DTOs.Producto;
using AppComercial.Entidades.Entidades;

namespace AppComercial.Windows.Mapper
{
    public static class MapperApp
    {
        //Marcas
        public static MarcaListDto MapperMarcaList(Marca marca)
        {
            return new MarcaListDto
            {
                Descripcion = marca.Descripcion,
                MarcaId = marca.MarcaId
            };
        }
        public static Marca MapperMarca(MarcaListDto marcaListDto)
        {
            return new Marca
            {
                MarcaId = marcaListDto.MarcaId,
                Descripcion = marcaListDto.Descripcion
            };
        }
        public static MarcaEditDto MapperMarcaEdit(Marca marca)
        {
            return new MarcaEditDto
            {
                MarcaId = marca.MarcaId,
                Descripcion = marca.Descripcion
            };
        }
        public static Marca MapperMarca(MarcaEditDto marcaEditDto)
        {
            return new Marca
            {
                MarcaId = marcaEditDto.MarcaId,
                Descripcion = marcaEditDto.Descripcion
            };
        }

        public static List<MarcaListDto> MapperListaMarcaListDto(List<Marca> lista)
        {
            return lista.Select(MapperMarcaList).ToList();
        }

        public static MarcaListDto MapearListEditDto(MarcaEditDto marcaDto)
        {
            return new MarcaListDto
            {
                MarcaId = marcaDto.MarcaId,
                Descripcion = marcaDto.Descripcion
            };
        }

        //Productos

        public static ProductoListDto MapperProductoList(Producto producto)
        {
            return new ProductoListDto
            {
                ProductoId = producto.ProductoId,
                Descripcion = producto.Descripcion,
                NombreMarca = producto.Marca!.Descripcion,
                PrecioCompra = producto.PrecioCompra,
                PrecioVenta = producto.PrecioVenta
            };
        }
        public static List<ProductoListDto> MapperListaProductoListDto(List<Producto> lista)
        {
            return lista.Select(MapperProductoList).ToList();
        }
    }
}
