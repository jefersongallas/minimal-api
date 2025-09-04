using MinimalAPI.Dominio.DTOs;
using MinimalAPI.Dominio.Entidades;
using MinimalAPI.Dominio.Interfaces;
using MinimalAPI.Infraestrutura.Db;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Mocks
{
    internal class VeiculoServicoMock : IVeiculoServico
    {
        private static List<Veiculo> veiculos = new List<Veiculo>()
        {
            new Veiculo { Id = 1, Nome = "Onix", Marca = "Chevrolet", Ano = 2020 },
            new Veiculo { Id = 2, Nome = "Gol", Marca = "Volkswagen", Ano = 2019 }
        };

        public void Apagar(Veiculo veiculo)
        {
            veiculos.Remove(veiculo);
        }

        public Veiculo? BuscaPorId(int id)
        {
            return veiculos.Find(v => v.Id == id);
        }

        public void Incluir(Veiculo veiculo)
        {
            veiculo.Id = veiculos.Count() + 1;
            veiculos.Add(veiculo);
        }

        public List<Veiculo> Todos(int? pagina = 1, string nome = null, string marca = null)
        {
            return veiculos;
        }

        public void Atualizar(Veiculo veiculo)
        {
            var veiculoExistente = BuscaPorId(veiculo.Id);

            if (veiculoExistente == null)
                throw new Exception("Veículo não encontrado");

            veiculoExistente.Nome = veiculo.Nome;
            veiculoExistente.Marca = veiculo.Marca;
            veiculoExistente.Ano = veiculo.Ano;
        }
    }
}
