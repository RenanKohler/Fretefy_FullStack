using Fretefy.Test.Domain.Entities;
using Fretefy.Test.Domain.Exceptions;
using Fretefy.Test.Domain.Interfaces.Repositories;
using Fretefy.Test.Domain.Services;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Fretefy.Test.Domain.Tests.Services
{
    public class RegiaoServiceTests
    {
        private readonly Cidade _saoPaulo = new Cidade(Guid.NewGuid(), "São Paulo", "SP");
        private readonly Cidade _curitiba = new Cidade(Guid.NewGuid(), "Curitiba", "PR");

        private readonly Mock<IRegiaoRepository> _regiaoRepository = new Mock<IRegiaoRepository>();
        private readonly Mock<ICidadeRepository> _cidadeRepository = new Mock<ICidadeRepository>();
        private readonly RegiaoService _service;

        public RegiaoServiceTests()
        {
            _cidadeRepository
                .Setup(repository => repository.ListByIds(It.IsAny<IEnumerable<Guid>>()))
                .Returns((IEnumerable<Guid> ids) =>
                    new[] { _saoPaulo, _curitiba }.Where(cidade => ids.Contains(cidade.Id)).ToList());

            _regiaoRepository
                .Setup(repository => repository.Create(It.IsAny<Regiao>()))
                .Returns((Regiao regiao) => regiao);

            _regiaoRepository
                .Setup(repository => repository.Update(It.IsAny<Regiao>()))
                .Returns((Regiao regiao) => regiao);

            _service = new RegiaoService(_regiaoRepository.Object, _cidadeRepository.Object);
        }

        [Fact]
        public void DeveCriarRegiaoComAsCidadesInformadas()
        {
            var regiao = _service.Create("Sudeste", new[] { _saoPaulo.Id, _curitiba.Id });

            Assert.Equal("Sudeste", regiao.Nome);
            Assert.Equal(2, regiao.Cidades.Count);
            _regiaoRepository.Verify(repository => repository.Create(It.IsAny<Regiao>()), Times.Once);
        }

        [Fact]
        public void NaoDeveCriarRegiaoComNomeJaCadastrado()
        {
            _regiaoRepository
                .Setup(repository => repository.ExisteComNome("Sudeste", null))
                .Returns(true);

            var excecao = Assert.Throws<DomainException>(
                () => _service.Create("Sudeste", new[] { _saoPaulo.Id }));

            Assert.Equal("Já existe uma região cadastrada com o nome Sudeste.", excecao.Message);
            _regiaoRepository.Verify(repository => repository.Create(It.IsAny<Regiao>()), Times.Never);
        }

        [Fact]
        public void NaoDeveCriarRegiaoSemCidades()
        {
            Assert.Throws<DomainException>(() => _service.Create("Sudeste", Array.Empty<Guid>()));
        }

        [Fact]
        public void NaoDeveCriarRegiaoComCidadeInexistente()
        {
            var inexistente = Guid.NewGuid();

            var excecao = Assert.Throws<DomainException>(() => _service.Create("Sudeste", new[] { inexistente }));

            Assert.Equal($"A cidade {inexistente} não foi encontrada.", excecao.Message);
        }

        [Fact]
        public void DeveIgnorarAPropriaRegiaoAoValidarNomeNaEdicao()
        {
            var regiao = RegiaoExistente();
            _regiaoRepository.Setup(repository => repository.Get(regiao.Id)).Returns(regiao);

            _service.Update(regiao.Id, "Sudeste", new[] { _curitiba.Id });

            _regiaoRepository.Verify(repository => repository.ExisteComNome("Sudeste", regiao.Id), Times.Once);
            _regiaoRepository.Verify(repository => repository.Update(regiao), Times.Once);
        }

        [Fact]
        public void DeveFalharAoEditarRegiaoInexistente()
        {
            _regiaoRepository.Setup(repository => repository.Get(It.IsAny<Guid>())).Returns((Regiao)null);

            Assert.Throws<EntidadeNaoEncontradaException>(
                () => _service.Update(Guid.NewGuid(), "Sudeste", new[] { _saoPaulo.Id }));
        }

        [Fact]
        public void DeveAlterarASituacaoDaRegiao()
        {
            var regiao = RegiaoExistente();
            _regiaoRepository.Setup(repository => repository.Get(regiao.Id)).Returns(regiao);

            Assert.False(_service.AlterarSituacao(regiao.Id, false).Ativa);
            Assert.True(_service.AlterarSituacao(regiao.Id, true).Ativa);
        }

        private Regiao RegiaoExistente()
        {
            var regiao = new Regiao("Sudeste");
            regiao.DefinirCidades(new[] { _saoPaulo });

            return regiao;
        }
    }
}
