using Fretefy.Test.Domain.Entities;
using Fretefy.Test.Domain.Exceptions;
using Fretefy.Test.Domain.Interfaces;
using Fretefy.Test.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Fretefy.Test.Domain.Services
{
    public class RegiaoService : IRegiaoService
    {
        private readonly IRegiaoRepository _regiaoRepository;
        private readonly ICidadeRepository _cidadeRepository;

        public RegiaoService(IRegiaoRepository regiaoRepository, ICidadeRepository cidadeRepository)
        {
            _regiaoRepository = regiaoRepository;
            _cidadeRepository = cidadeRepository;
        }

        public IEnumerable<Regiao> List()
        {
            return _regiaoRepository.List();
        }

        public IEnumerable<Regiao> Query(string terms, bool? ativa)
        {
            return _regiaoRepository.Query(terms, ativa);
        }

        public Regiao Get(Guid id)
        {
            return _regiaoRepository.Get(id);
        }

        public Regiao Create(string nome, IEnumerable<Guid> cidadeIds)
        {
            var regiao = new Regiao(nome);

            GarantirNomeDisponivel(regiao.Nome);
            regiao.DefinirCidades(ResolverCidades(cidadeIds));

            return _regiaoRepository.Create(regiao);
        }

        public Regiao Update(Guid id, string nome, IEnumerable<Guid> cidadeIds)
        {
            var regiao = ObterOuFalhar(id);

            regiao.DefinirNome(nome);
            GarantirNomeDisponivel(regiao.Nome, id);
            regiao.DefinirCidades(ResolverCidades(cidadeIds));
            regiao.RegistrarAlteracao();

            return _regiaoRepository.Update(regiao);
        }

        public Regiao AlterarSituacao(Guid id, bool ativa)
        {
            var regiao = ObterOuFalhar(id);

            if (ativa)
                regiao.Ativar();
            else
                regiao.Desativar();

            return _regiaoRepository.Update(regiao);
        }

        public void Delete(Guid id)
        {
            _regiaoRepository.Delete(ObterOuFalhar(id));
        }

        private Regiao ObterOuFalhar(Guid id)
        {
            return _regiaoRepository.Get(id)
                ?? throw EntidadeNaoEncontradaException.Para("A região", id);
        }

        private void GarantirNomeDisponivel(string nome, Guid? idIgnorado = null)
        {
            if (_regiaoRepository.ExisteComNome(nome, idIgnorado))
                throw new DomainException($"Já existe uma região cadastrada com o nome {nome}.");
        }

        /// <summary>
        /// Converte os ids recebidos da API em cidades existentes, falhando quando algum id é inválido.
        /// A duplicidade dentro da região é validada pela própria entidade.
        /// </summary>
        private IEnumerable<Cidade> ResolverCidades(IEnumerable<Guid> cidadeIds)
        {
            var ids = (cidadeIds ?? Enumerable.Empty<Guid>()).ToList();

            if (!ids.Any())
                throw new DomainException("Informe ao menos uma cidade para a região.");

            var cidades = _cidadeRepository.ListByIds(ids.Distinct()).ToList();

            var inexistente = ids.FirstOrDefault(id => cidades.All(cidade => cidade.Id != id));
            if (inexistente != Guid.Empty)
                throw new DomainException($"A cidade {inexistente} não foi encontrada.");

            // Preserva a ordem informada pelo usuário e mantém eventuais repetições,
            // para que a entidade possa acusar a cidade duplicada pelo nome.
            return ids.Select(id => cidades.First(cidade => cidade.Id == id));
        }
    }
}
