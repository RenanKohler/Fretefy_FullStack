using Fretefy.Test.Application.DTOs;
using Fretefy.Test.Domain.ValueObjects;
using System;
using System.Collections.Generic;

namespace Fretefy.Test.Application.Interfaces
{
    /// <summary>
    /// Orquestra os casos de uso do cadastro de regiões e isola o controller das entidades de domínio.
    /// </summary>
    public interface IRegiaoAppService
    {
        IEnumerable<RegiaoDto> Listar(string termo, bool? ativa);
        RegiaoDto Obter(Guid id);
        RegiaoDto Criar(SalvarRegiaoRequest request);
        RegiaoDto Atualizar(Guid id, SalvarRegiaoRequest request);
        RegiaoDto AlterarSituacao(Guid id, bool ativa);
        void Remover(Guid id);
        ArquivoExportado Exportar(string termo, bool? ativa);
    }
}
