using System;

namespace Fretefy.Test.Domain.Entities
{
    /// <summary>
    /// Vínculo entre uma região e uma cidade, materializando o relacionamento 1..N exigido
    /// pelas tabelas Regiao e RegiaoCidade.
    /// </summary>
    public class RegiaoCidade : IEntity
    {
        protected RegiaoCidade()
        {
        }

        public RegiaoCidade(Regiao regiao, Cidade cidade)
        {
            if (regiao == null)
                throw new ArgumentNullException(nameof(regiao));

            if (cidade == null)
                throw new ArgumentNullException(nameof(cidade));

            // O Id é deliberadamente deixado vazio: ao editar uma região, o novo vínculo é
            // descoberto pelo change tracker a partir da coleção da região já rastreada, e um Id
            // preenchido faria o EF interpretá-lo como registro existente (UPDATE em vez de INSERT).
            Regiao = regiao;
            RegiaoId = regiao.Id;
            Cidade = cidade;
            CidadeId = cidade.Id;
        }

        public Guid Id { get; set; }

        public Guid RegiaoId { get; private set; }

        public Regiao Regiao { get; private set; }

        public Guid CidadeId { get; private set; }

        public Cidade Cidade { get; private set; }
    }
}
