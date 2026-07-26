using Fretefy.Test.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Fretefy.Test.Domain.Interfaces.Repositories
{
    public interface IRegiaoRepository
    {
        IEnumerable<Regiao> List();
        IEnumerable<Regiao> Query(string terms, bool? ativa);
        Regiao Get(Guid id);
        bool ExisteComNome(string nome, Guid? idIgnorado = null);
        Regiao Create(Regiao regiao);
        Regiao Update(Regiao regiao);
        void Delete(Regiao regiao);
    }
}
