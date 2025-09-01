using Microsoft.EntityFrameworkCore;
using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.Services;
using InventarioRaju.Domain.Contracts;

using InventarioRaju.Infrastructure.Contex;
using InventarioRaju.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace InventarioRaju.UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();


            var opt = new DbContextOptionsBuilder<InventarioRajuContext>()
           .UseSqlServer("Serve=LAPTOP-TO84IVO3;Database=InventarioRajuDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True") // Provide your actual connection string
           .Options;
            // 1. 
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("rajusettings.json")
                .Build();

            // 2. Registramos las dependecias
            var services = new ServiceCollection();

            //Registramos el contexto de la base de datos
            services.AddDbContext<InventarioRajuContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("SQLConnection")));

            //Registramos los repositorios
          
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<IMarcaRepository, MarcaRepository>();
            services.AddScoped<IUbicacionRepository, UbicacionRepository>();
            services.AddScoped<IProductoRepository, ProductoRepository>();
            services.AddScoped<IProveedorRepository, ProveedorRepository>();
            services.AddScoped<IMovimientoRepository, MovimientoRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();

            //Registramos los servicios

            services.AddScoped<ICategoriaService, CategoriaService>();
            services.AddScoped<IMarcaService, MarcaService>();
            services.AddScoped<IUbicacionService, UbicacionService>();
            services.AddScoped<IProductoService, ProductoService>();
            services.AddScoped<IProveedorService, ProveedorService>();
            services.AddScoped<IMovimientoService, MovimientoService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IEmpleadoService, EmpleadoService>();




            //Registramos el formulario

            services.AddTransient<CategoriaUI>();
            services.AddTransient<MarcaUI>();
            services.AddTransient<UbicacionUI>();
            services.AddTransient<ProductoUI>();
            services.AddTransient<ProveedorUI>();
            services.AddTransient<MovimientoUI>();
            services.AddTransient<UsuarioUI>();
            services.AddTransient<EmpleadoUI>();

            // 3. Creamos el proveedor de servicios
            var provider = services.BuildServiceProvider();

            // 4. Ejecutamos la aplicación

            //System.Windows.Forms.Application.Run(provider.GetRequiredService<CategoryUI>());
            System.Windows.Forms.Application.Run(provider.GetRequiredService<ProveedorUI>());








        }
    }
}