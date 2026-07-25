using Fretefy.Test.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Fretefy.Test.Domain.Entities
{
    /// <summary>
    /// Raiz de agregação do cadastro: uma região é um nome e o conjunto de cidades que a compõem.
    /// As invariantes (nome preenchido, ao menos uma cidade, cidades não repetidas) são garantidas
    /// aqui, e não no controller ou no service, para que a entidade nunca exista em estado inválido.
    /// </summary>
    public class Regiao : IEntity
    {
        public const int TamanhoMaximoNome = 200;

        protected Regiao()
        {
            Cidades = new List<RegiaoCidade>();
        }

        public Regiao(string nome) : this()
        {
            Id = Guid.NewGuid();
            DataCriacao = DateTime.UtcNow;
            Ativa = true;

            DefinirNome(nome);
        }

        public Guid Id { get; set; }

        public string Nome { get; private set; }

        public bool Ativa { get; private set; }

        public DateTime DataCriacao { get; private set; }

        public DateTime? DataAlteracao { get; private set; }

        public ICollection<RegiaoCidade> Cidades { get; private set; }

        public void DefinirNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new DomainException("O nome da região é obrigatório.");

            nome = nome.Trim();

            if (nome.Length > TamanhoMaximoNome)
                throw new DomainException($"O nome da região deve ter no máximo {TamanhoMaximoNome} caracteres.");

            Nome = nome;
        }

        /// <summary>
        /// Sincroniza as cidades da região preservando os vínculos já persistidos, de forma que
        /// uma edição só gere INSERT/DELETE para o que realmente mudou.
        /// </summary>
        public void DefinirCidades(IEnumerable<Cidade> cidades)
        {
            var informadas = (cidades ?? Enumerable.Empty<Cidade>()).Where(cidade => cidade != null).ToList();

            if (!informadas.Any())
                throw new DomainException("Informe ao menos uma cidade para a região.");

            var duplicada = informadas.GroupBy(cidade => cidade.Id).FirstOrDefault(grupo => grupo.Count() > 1)?.First();
            if (duplicada != null)
                throw new DomainException($"A cidade {duplicada.Nome}/{duplicada.UF} foi informada mais de uma vez na região.");

            var idsInformados = informadas.Select(cidade => cidade.Id).ToList();

            foreach (var removida in Cidades.Where(vinculo => !idsInformados.Contains(vinculo.CidadeId)).ToList())
                Cidades.Remove(removida);

            foreach (var incluida in informadas.Where(cidade => Cidades.All(vinculo => vinculo.CidadeId != cidade.Id)))
                Cidades.Add(new RegiaoCidade(this, incluida));
        }

        public void Ativar()
        {
            if (Ativa)
                return;

            Ativa = true;
            RegistrarAlteracao();
        }

        public void Desativar()
        {
            if (!Ativa)
                return;

            Ativa = false;
            RegistrarAlteracao();
        }

        public void RegistrarAlteracao()
        {
            DataAlteracao = DateTime.UtcNow;
        }
    }
}
