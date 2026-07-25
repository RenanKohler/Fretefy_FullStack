using Fretefy.Test.Application.DTOs;
using Fretefy.Test.Application.Interfaces;
using Fretefy.Test.Application.Mappings;
using Fretefy.Test.Domain.Entities;
using Fretefy.Test.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Fretefy.Test.Application.Services
{
    public class CidadeAppService : ICidadeAppService
    {
        private readonly ICidadeService _cidadeService;

        public CidadeAppService(ICidadeService cidadeService)
        {
            _cidadeService = cidadeService;
        }

        public IEnumerable<CidadeDto> Listar(string uf, string termo)
        {
            IEnumerable<Cidade> cidades;

            if (!string.IsNullOrWhiteSpace(termo))
                cidades = _cidadeService.Query(termo);
            else if (!string.IsNullOrWhiteSpace(uf))
                cidades = _cidadeService.ListByUf(uf);
            else
                cidades = _cidadeService.List();

            return cidades
                .ToDto()
                .OrderBy(cidade => cidade.Nome)
                .ThenBy(cidade => cidade.UF)
                .ToList();
        }

        public CidadeDto Obter(Guid id)
        {
            return _cidadeService.Get(id).ToDto();
        }
    }
}
