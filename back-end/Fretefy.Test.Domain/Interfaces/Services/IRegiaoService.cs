using Fretefy.Test.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Fretefy.Test.Domain.Interfaces
{
    public interface IRegiaoService
    {
        IEnumerable<Regiao> List();
        IEnumerable<Regiao> Query(string terms, bool? ativa);
        Regiao Get(Guid id);
        Regiao Create(string nome, IEnumerable<Guid> cidadeIds);
        Regiao Update(Guid id, string nome, IEnumerable<Guid> cidadeIds);
        Regiao AlterarSituacao(Guid id, bool ativa);
        void Delete(Guid id);
    }
}
