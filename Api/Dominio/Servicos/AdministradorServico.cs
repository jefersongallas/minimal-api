using Microsoft.EntityFrameworkCore;
using MinimalAPI.Dominio.DTOs;
using MinimalAPI.Dominio.Entidades;
using MinimalAPI.Dominio.Interfaces;
using MinimalAPI.Infraestrutura.Db;

namespace MinimalAPI.Dominio.Servicos
{
    public class AdministradorServico : IAdministradorServico
    {
        private readonly DbContexto _dbContexto;
        public AdministradorServico(DbContexto db)
        {
            _dbContexto = db;
        }

        public Administrador? BuscaPorId(int id)
        {
            return _dbContexto.Administradores
                .Where(a => a.Id == id)
                .FirstOrDefault();
        }

        public Administrador Incluir(Administrador administrador)
        {
            _dbContexto.Administradores.Add(administrador);
            _dbContexto.SaveChanges();

            return administrador;
        }

        public Administrador? Login(LoginDTO loginDTO)
        {
            return _dbContexto.Administradores.Where(a => a.Email == loginDTO.Email && a.Senha == loginDTO.Senha).FirstOrDefault();
        }

        public List<Administrador> Todos(int? pagina)
        {
            var query = _dbContexto.Administradores.AsQueryable();
            int itensPorPagina = 10;

            if (pagina != null)
            {
                query = query.Skip((pagina.Value - 1) * itensPorPagina).Take(itensPorPagina);
            }

            return query.ToList();
        }
    }
}
