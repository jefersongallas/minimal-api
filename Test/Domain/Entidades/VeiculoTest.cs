using MinimalAPI.Dominio.Entidades;
using System.ComponentModel;

namespace Test.Domain.Entidades
{
    [TestClass]
    public class VeiculoTest
    {
        [TestMethod]
        public void TestarGetSetPropriedades()
        {
            // Arrange
            var veiculo = new Veiculo();

            // Act
            veiculo.Id = 1;
            veiculo.Marca = "Teste";
            veiculo.Nome = "ModeloTeste";
            veiculo.Ano = 2020;

            // Assert
            Assert.AreEqual(1, veiculo.Id);
            Assert.AreEqual("Teste", veiculo.Marca);
            Assert.AreEqual("ModeloTeste", veiculo.Nome);
            Assert.AreEqual(2020, veiculo.Ano);
        }
    }
}
