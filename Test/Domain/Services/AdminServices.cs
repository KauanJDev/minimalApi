using Microsoft.Extensions.Configuration;
using minimalApi.Infraestructure.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using minimalApi.Domain.Entities;
using minimalApi.Domain.Services;

namespace Test.Domain.Services
{
    [TestClass]
    public class AdminServicesTest
    {
        private static DataContext CreateContext()
        {
            var assemblyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var path = Path.GetFullPath(Path.Combine(assemblyPath ?? "", "..", "..", ".."));

            var builder = new ConfigurationBuilder()
                .SetBasePath(path ?? Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();

            var configuration = builder.Build();

            var optionsBuilder = new DbContextOptionsBuilder<DataContext>();
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            optionsBuilder.UseSqlServer(connectionString);

            return new DataContext(optionsBuilder.Options);
        }

        [TestMethod]
        public void TrySaveAdmin() { 
            // Arrange
            var context = CreateContext();
            context.Database.ExecuteSqlRaw("TRUNCATE TABLE Admins");

            var adm = new Admin();
            adm.Id = 2;
            adm.Email = "teste@teste.com";
            adm.Password = "teste";
            adm.Perfil = "Adm";

            var adminService = new AdminService(context);

            // Act
            adminService.Create(adm);

            // Assert
            Assert.AreEqual(2, adminService.All().Count());
        }

        [TestMethod]
        public void TestandoBuscaPorId()
        {
            // Arrange
            var context = CreateContext();
            context.Database.ExecuteSqlRaw("TRUNCATE TABLE Admins");

            var adm = new Admin();
            adm.Id = 1;
            adm.Email = "teste@teste.com";
            adm.Password = "teste";
            adm.Perfil = "Adm";

            var administradorServico = new AdminService(context);

            // Act
            administradorServico.Create(adm);
            var admDoBanco = administradorServico.Get(adm.Id);

            // Assert
            Assert.AreEqual(1, admDoBanco?.Id);
        }
    }
}
