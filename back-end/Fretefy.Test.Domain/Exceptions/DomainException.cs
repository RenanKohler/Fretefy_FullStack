using System;

namespace Fretefy.Test.Domain.Exceptions
{
    /// <summary>
    /// Representa a violação de uma regra de negócio. É traduzida para HTTP 400 pela API.
    /// </summary>
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message)
        {
        }
    }
}
