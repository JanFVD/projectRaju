using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;


namespace InventarioRaju.Infrastructure.Contex
{
    public class InventarioRajuContextFactory : IDesignTimeDbContextFactory<InventarioRajuContext>
    {
        public InventarioRajuContext CreateDbContext(string[] args)
        {

            string basePath = Path.Combine(Directory.GetCurrentDirectory());
            Console.WriteLine($"BasePath: {basePath}");

            var configurationBuilder = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("rajusettings.json")
                .Build();

            var connectionString = configurationBuilder.GetConnectionString("SQLConnection");
            Console.WriteLine($"ConnectionString: {connectionString}");

            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidCastException("No se encontró la cadea de conexión");

            var builder = new DbContextOptionsBuilder<InventarioRajuContext>();
            builder.UseSqlServer(connectionString);

            return new InventarioRajuContext(builder.Options);


        }
    }
}
