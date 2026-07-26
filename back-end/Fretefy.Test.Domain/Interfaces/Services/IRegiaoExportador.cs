using Fretefy.Test.Domain.Entities;
using Fretefy.Test.Domain.ValueObjects;
using System.Collections.Generic;

namespace Fretefy.Test.Domain.Interfaces
{
    /// <summary>
    /// Porta de exportação da listagem de regiões. O domínio declara o contrato e a infraestrutura
    /// decide o formato (a implementação atual gera XLSX).
    /// </summary>
    public interface IRegiaoExportador
    {
        ArquivoExportado Exportar(IEnumerable<Regiao> regioes);
    }
}
