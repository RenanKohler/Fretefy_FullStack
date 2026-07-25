using System;

namespace Fretefy.Test.Domain.Exceptions
{
    /// <summary>
    /// Indica que a entidade solicitada não existe. É traduzida para HTTP 404 pela API.
    /// </summary>
    public class EntidadeNaoEncontradaException : Exception
    {
        public EntidadeNaoEncontradaException(string message) : base(message)
        {
        }

        public static EntidadeNaoEncontradaException Para(string entidade, Guid id)
        {
            return new EntidadeNaoEncontradaException($"{entidade} '{id}' não foi encontrada.");
        }
    }
}
