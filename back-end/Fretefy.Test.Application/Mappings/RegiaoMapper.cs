using Fretefy.Test.Application.DTOs;
using Fretefy.Test.Domain.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Fretefy.Test.Application.Mappings
{
    /// <summary>
    /// Tradução entre entidades de domínio e DTOs. Mantida manual para evitar mais uma dependência
    /// externa em um projeto deste porte.
    /// </summary>
    public static class RegiaoMapper
    {
        public static CidadeDto ToDto(this Cidade cidade)
        {
            if (cidade == null)
                return null;

            return new CidadeDto
            {
                Id = cidade.Id,
                Nome = cidade.Nome?.Trim(),
                UF = cidade.UF?.Trim().ToUpperInvariant()
            };
        }

        public static IEnumerable<CidadeDto> ToDto(this IEnumerable<Cidade> cidades)
        {
            return (cidades ?? Enumerable.Empty<Cidade>()).Select(ToDto);
        }

        public static RegiaoDto ToDto(this Regiao regiao)
        {
            if (regiao == null)
                return null;

            return new RegiaoDto
            {
                Id = regiao.Id,
                Nome = regiao.Nome,
                Ativa = regiao.Ativa,
                DataCriacao = regiao.DataCriacao,
                DataAlteracao = regiao.DataAlteracao,
                Cidades = regiao.Cidades
                    .Select(vinculo => vinculo.Cidade.ToDto())
                    .OrderBy(cidade => cidade.Nome)
                    .ToList()
            };
        }

        public static IEnumerable<RegiaoDto> ToDto(this IEnumerable<Regiao> regioes)
        {
            return (regioes ?? Enumerable.Empty<Regiao>()).Select(ToDto);
        }
    }
}
