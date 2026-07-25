using Fretefy.Test.Domain.Entities;
using Fretefy.Test.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Fretefy.Test.Infra.EntityFramework.Repositories
{
    public class RegiaoRepository : IRegiaoRepository
    {
        private readonly DbContext _dbContext;
        private readonly DbSet<Regiao> _dbSet;

        public RegiaoRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = dbContext.Set<Regiao>();
        }

        public IEnumerable<Regiao> List()
        {
            return Consulta().OrderBy(regiao => regiao.Nome).ToList();
        }

        public IEnumerable<Regiao> Query(string terms, bool? ativa)
        {
            var query = Consulta();

            if (!string.IsNullOrWhiteSpace(terms))
            {
                var filtro = $"%{terms.Trim()}%";
                query = query.Where(regiao =>
                    EF.Functions.Like(regiao.Nome, filtro) ||
                    regiao.Cidades.Any(vinculo => EF.Functions.Like(vinculo.Cidade.Nome, filtro) ||
                                                  EF.Functions.Like(vinculo.Cidade.UF, filtro)));
            }

            if (ativa.HasValue)
                query = query.Where(regiao => regiao.Ativa == ativa.Value);

            return query.OrderBy(regiao => regiao.Nome).ToList();
        }

        public Regiao Get(Guid id)
        {
            return Consulta().FirstOrDefault(regiao => regiao.Id == id);
        }

        public bool ExisteComNome(string nome, Guid? idIgnorado = null)
        {
            if (string.IsNullOrWhiteSpace(nome))
                return false;

            var normalizado = nome.Trim().ToUpper();

            return _dbSet.Any(regiao => regiao.Nome.ToUpper() == normalizado
                                        && (!idIgnorado.HasValue || regiao.Id != idIgnorado.Value));
        }

        public Regiao Create(Regiao regiao)
        {
            _dbSet.Add(regiao);
            _dbContext.SaveChanges();

            return Get(regiao.Id);
        }

        public Regiao Update(Regiao regiao)
        {
            // Quando a região vem do Get() ela já está sendo rastreada e o SaveChanges basta.
            // O Update() cobre o cenário de uma instância desanexada chegar até aqui.
            if (_dbContext.Entry(regiao).State == EntityState.Detached)
                _dbSet.Update(regiao);

            _dbContext.SaveChanges();

            return Get(regiao.Id);
        }

        public void Delete(Regiao regiao)
        {
            _dbSet.Remove(regiao);
            _dbContext.SaveChanges();
        }

        private IQueryable<Regiao> Consulta()
        {
            return _dbSet
                .Include(regiao => regiao.Cidades)
                .ThenInclude(vinculo => vinculo.Cidade);
        }
    }
}
