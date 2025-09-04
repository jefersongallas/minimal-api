
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MinimalAPI.Dominio.Entidades;
using MinimalAPI.Dominio.Servicos;
using MinimalAPI.Infraestrutura.Db;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.ConstrainedExecution;

namespace Test.Domain.Servicos
{
    [TestClass]
    public class AdministradorServicoTest
    {
        private DbContexto CriarContextoDeTeste()
        {
            var assemblyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var path = Directory.GetParent(assemblyPath ?? string.Empty)?.Parent?.Parent?.FullName;

            var builder = new ConfigurationBuilder()
                .SetBasePath(path ?? Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();

            var configuration = builder.Build();

            return new DbContexto(configuration);
        }

        [TestMethod]
        public void TestarSalvarAdministrador()
        {
            // Arrange
            var context = CriarContextoDeTeste();
            context.Database.ExecuteSqlRaw("truncate table administradores");

            var adm = new Administrador();
            adm.Id = 1;
            adm.Email = "teste@teste.com";
            adm.Senha = "teste";
            adm.Perfil = "Adm";

            var administradorServico = new AdministradorServico(context);

            // Act
            administradorServico.Incluir(adm);
            var admBanco = administradorServico.BuscaPorId(adm.Id);

            // Assert
            Assert.AreEqual(1, administradorServico.Todos(1).Count());
            Assert.AreEqual(1, admBanco?.Id);
            Assert.AreEqual("Adm", admBanco?.Perfil);
        }
        [TestMethod]
        public void TestarSalvarEditor()
        {
            // Arrange
            var context = CriarContextoDeTeste();
            context.Database.ExecuteSqlRaw("delete from administradores where id = 2");

            var adm = new Administrador();
            adm.Id = 2;
            adm.Email = "editor@teste.com";
            adm.Senha = "teste";
            adm.Perfil = "Editor";

            var administradorServico = new AdministradorServico(context);

            // Act
            administradorServico.Incluir(adm);
            var admBanco = administradorServico.BuscaPorId(adm.Id);

            // Assert
            Assert.AreEqual(2, administradorServico.Todos(1).Count());
            Assert.AreEqual(2, admBanco?.Id);
            Assert.AreEqual("Editor", admBanco?.Perfil);
        }
    }
}
