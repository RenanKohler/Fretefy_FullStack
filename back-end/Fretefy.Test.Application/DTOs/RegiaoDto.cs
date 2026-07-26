using System;
using System.Collections.Generic;

namespace Fretefy.Test.Application.DTOs
{
    public class RegiaoDto
    {
        public RegiaoDto()
        {
            Cidades = new List<CidadeDto>();
        }

        public Guid Id { get; set; }

        public string Nome { get; set; }

        public bool Ativa { get; set; }

        public DateTime DataCriacao { get; set; }

        public DateTime? DataAlteracao { get; set; }

        public IList<CidadeDto> Cidades { get; set; }
    }
}
