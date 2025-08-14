using System;

namespace SortingServiceLib.Exceptions
{
    /// <summary>Exceção específica para erros do serviço de ordenação.</summary>
    public class OrdenacaoException : Exception
    {
        public OrdenacaoException() { }
        public OrdenacaoException(string message) : base(message) { }
        public OrdenacaoException(string message, Exception inner) : base(message, inner) { }
    }
}
