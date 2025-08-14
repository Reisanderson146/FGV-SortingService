using System.Collections.Generic;
using SortingServiceLib.Models;

namespace SortingServiceLib.Interfaces
{
    /// <summary>Nome mencionado no enunciado.</summary>
    public interface OrdenacaoLivros
    {
        List<Livro> SortLivros(IEnumerable<Livro> livros);
    }

    /// <summary>Convenção .NET com prefixo I; herda da interface do enunciado.</summary>
    public interface IOrdenacaoLivros : OrdenacaoLivros
    {
    }
}
