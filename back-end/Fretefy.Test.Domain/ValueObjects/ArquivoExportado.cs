using System;

namespace Fretefy.Test.Domain.ValueObjects
{
    /// <summary>
    /// Resultado de uma exportação, independente do formato gerado.
    /// </summary>
    public class ArquivoExportado
    {
        public ArquivoExportado(string nomeArquivo, string contentType, byte[] conteudo)
        {
            if (string.IsNullOrWhiteSpace(nomeArquivo))
                throw new ArgumentNullException(nameof(nomeArquivo));

            if (string.IsNullOrWhiteSpace(contentType))
                throw new ArgumentNullException(nameof(contentType));

            NomeArquivo = nomeArquivo;
            ContentType = contentType;
            Conteudo = conteudo ?? throw new ArgumentNullException(nameof(conteudo));
        }

        public string NomeArquivo { get; }

        public string ContentType { get; }

        public byte[] Conteudo { get; }
    }
}
