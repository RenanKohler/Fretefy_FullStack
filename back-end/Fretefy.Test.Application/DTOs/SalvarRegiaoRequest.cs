using System;
using System.Collections.Generic;

namespace Fretefy.Test.Application.DTOs
{
    /// <summary>
    /// Payload de criação/edição de região. As cidades trafegam por id porque a lista de cidades
    /// é um cadastro fechado servido pelo próprio back-end.
    /// </summary>
    public class SalvarRegiaoRequest
    {
        public SalvarRegiaoRequest()
        {
            CidadeIds = new List<Guid>();
        }

        public string Nome { get; set; }

        public IList<Guid> CidadeIds { get; set; }
    }
}
