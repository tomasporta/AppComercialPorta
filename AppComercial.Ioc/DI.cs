
using AppComercial.Datos;
using AppComercial.Datos.Interfaces;
using AppComercial.Datos.Repositorios;
using AppComercial.Servicios.Interfaces;
using AppComercial.Servicios.Servicios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;

namespace AppComercial.Ioc
{
    public static class DI
    {
        public static IServiceProvider ConfigurarDI()
        {
            var services = new ServiceCollection();

            services.AddDbContext<ComercialDbContext>(options =>
            {
                options.UseSqlServer(ConfigurationManager
                    .ConnectionStrings["MiConexion"]
                    .ConnectionString);
            });
            services.AddScoped<IRepositorioMarca, RepositorioMarca>();
            services.AddScoped<IRepositorioProducto, RepositorioProducto>();

            services.AddScoped<IServicioMarca, ServicioMarca>();
            services.AddScoped<IServicioProducto, ServicioProducto>();

            return services.BuildServiceProvider();
        }
    }
}
