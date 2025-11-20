using AppComercial.Ioc;
using AppComercial.Servicios.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace AppComercial.Windows
{
    internal static class Program
    {
        public static IServiceProvider serviceProvider = null!;
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            serviceProvider = DI.ConfigurarDI();
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            var servicioMarcas = serviceProvider.GetRequiredService<IServicioMarca>();
            var servicioProductos = serviceProvider.GetRequiredService<IServicioProducto>();
            Application.Run(new FrmPrincipal(servicioMarcas,servicioProductos));
        }
    }
}