using Fretefy.Test.Application.DTOs;
using System;
using System.Collections.Generic;

namespace Fretefy.Test.Application.Interfaces
{
    public interface ICidadeAppService
    {
        IEnumerable<CidadeDto> Listar(string uf, string termo);
        CidadeDto Obter(Guid id);
    }
}
