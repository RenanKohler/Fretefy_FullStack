using System;

namespace Fretefy.Test.Application.DTOs
{
    public class CidadeDto
    {
        public Guid Id { get; set; }

        public string Nome { get; set; }

        public string UF { get; set; }

        /// <summary>
        /// Texto pronto para exibição no seletor do front-end e nas planilhas exportadas.
        /// </summary>
        public string Descricao => $"{Nome}/{UF}";
    }
}
