using Fretefy.Test.Application.DTOs;
using Fretefy.Test.Application.Interfaces;
using Fretefy.Test.Application.Mappings;
using Fretefy.Test.Domain.Exceptions;
using Fretefy.Test.Domain.Interfaces;
using Fretefy.Test.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Fretefy.Test.Application.Services
{
    public class RegiaoAppService : IRegiaoAppService
    {
        private readonly IRegiaoService _regiaoService;
        private readonly IRegiaoExportador _regiaoExportador;

        public RegiaoAppService(IRegiaoService regiaoService, IRegiaoExportador regiaoExportador)
        {
            _regiaoService = regiaoService;
            _regiaoExportador = regiaoExportador;
        }

        public IEnumerable<RegiaoDto> Listar(string termo, bool? ativa)
        {
            return ListarRegioes(termo, ativa).ToDto();
        }

        public RegiaoDto Obter(Guid id)
        {
            var regiao = _regiaoService.Get(id)
                ?? throw EntidadeNaoEncontradaException.Para("A região", id);

            return regiao.ToDto();
        }

        public RegiaoDto Criar(SalvarRegiaoRequest request)
        {
            GarantirRequisicaoPreenchida(request);

            return _regiaoService.Create(request.Nome, request.CidadeIds).ToDto();
        }

        public RegiaoDto Atualizar(Guid id, SalvarRegiaoRequest request)
        {
            GarantirRequisicaoPreenchida(request);

            return _regiaoService.Update(id, request.Nome, request.CidadeIds).ToDto();
        }

        public RegiaoDto AlterarSituacao(Guid id, bool ativa)
        {
            return _regiaoService.AlterarSituacao(id, ativa).ToDto();
        }

        public void Remover(Guid id)
        {
            _regiaoService.Delete(id);
        }

        public ArquivoExportado Exportar(string termo, bool? ativa)
        {
            return _regiaoExportador.Exportar(ListarRegioes(termo, ativa));
        }

        private IEnumerable<Domain.Entities.Regiao> ListarRegioes(string termo, bool? ativa)
        {
            if (string.IsNullOrWhiteSpace(termo) && !ativa.HasValue)
                return _regiaoService.List();

            return _regiaoService.Query(termo, ativa);
        }

        private static void GarantirRequisicaoPreenchida(SalvarRegiaoRequest request)
        {
            if (request == null)
                throw new DomainException("Os dados da região não foram informados.");
        }
    }
}
