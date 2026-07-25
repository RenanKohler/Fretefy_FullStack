using Fretefy.Test.Domain.Entities;
using Fretefy.Test.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Fretefy.Test.Domain.Tests.Entities
{
    public class RegiaoTests
    {
        private static readonly Cidade SaoPaulo = new Cidade(Guid.NewGuid(), "São Paulo", "SP");
        private static readonly Cidade RioDeJaneiro = new Cidade(Guid.NewGuid(), "Rio de Janeiro", "RJ");
        private static readonly Cidade Curitiba = new Cidade(Guid.NewGuid(), "Curitiba", "PR");

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void NaoDeveCriarRegiaoSemNome(string nome)
        {
            var excecao = Assert.Throws<DomainException>(() => new Regiao(nome));

            Assert.Equal("O nome da região é obrigatório.", excecao.Message);
        }

        [Fact]
        public void DeveRemoverEspacosDoNome()
        {
            Assert.Equal("Sudeste", new Regiao("  Sudeste  ").Nome);
        }

        [Fact]
        public void NaoDeveAceitarNomeAcimaDoTamanhoMaximo()
        {
            var nome = new string('a', Regiao.TamanhoMaximoNome + 1);

            Assert.Throws<DomainException>(() => new Regiao(nome));
        }

        [Fact]
        public void DeveNascerAtiva()
        {
            Assert.True(new Regiao("Sudeste").Ativa);
        }

        [Fact]
        public void NaoDeveAceitarRegiaoSemCidades()
        {
            var regiao = new Regiao("Sudeste");

            var excecao = Assert.Throws<DomainException>(() => regiao.DefinirCidades(new List<Cidade>()));

            Assert.Equal("Informe ao menos uma cidade para a região.", excecao.Message);
        }

        [Fact]
        public void NaoDeveAceitarCidadeRepetida()
        {
            var regiao = new Regiao("Sudeste");

            var excecao = Assert.Throws<DomainException>(
                () => regiao.DefinirCidades(new[] { SaoPaulo, RioDeJaneiro, SaoPaulo }));

            Assert.Equal("A cidade São Paulo/SP foi informada mais de uma vez na região.", excecao.Message);
        }

        [Fact]
        public void DeveVincularAsCidadesInformadas()
        {
            var regiao = new Regiao("Sudeste");

            regiao.DefinirCidades(new[] { SaoPaulo, RioDeJaneiro });

            Assert.Equal(new[] { SaoPaulo.Id, RioDeJaneiro.Id }, regiao.Cidades.Select(c => c.CidadeId));
        }

        [Fact]
        public void DevePreservarOsVinculosQueContinuamNaRegiao()
        {
            var regiao = new Regiao("Sudeste");
            regiao.DefinirCidades(new[] { SaoPaulo, RioDeJaneiro });
            var vinculoOriginal = regiao.Cidades.First(c => c.CidadeId == SaoPaulo.Id);

            regiao.DefinirCidades(new[] { SaoPaulo, Curitiba });

            Assert.Same(vinculoOriginal, regiao.Cidades.First(c => c.CidadeId == SaoPaulo.Id));
            Assert.DoesNotContain(regiao.Cidades, c => c.CidadeId == RioDeJaneiro.Id);
            Assert.Contains(regiao.Cidades, c => c.CidadeId == Curitiba.Id);
        }

        [Fact]
        public void DeveAtivarEDesativarRegistrandoAAlteracao()
        {
            var regiao = new Regiao("Sudeste");

            regiao.Desativar();
            Assert.False(regiao.Ativa);
            Assert.NotNull(regiao.DataAlteracao);

            regiao.Ativar();
            Assert.True(regiao.Ativa);
        }

        [Fact]
        public void NaoDeveRegistrarAlteracaoAoAtivarRegiaoJaAtiva()
        {
            var regiao = new Regiao("Sudeste");

            regiao.Ativar();

            Assert.Null(regiao.DataAlteracao);
        }
    }
}
