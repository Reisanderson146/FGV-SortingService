using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SortingServiceLib.Exceptions;
using SortingServiceLib.Interfaces;
using SortingServiceLib.Models;

namespace SortingServiceLib.Services
{
    /// <summary>
    /// Serviço de ordenação configurável por atributos e direções.
    /// </summary>
    public class SortingService : IOrdenacaoLivros
    {
        private readonly List<SortCriterion> _criteria;

        public SortingService(List<SortCriterion> criteria)
        {
            _criteria = criteria ?? new List<SortCriterion>();
        }

        public List<Livro> SortLivros(IEnumerable<Livro> livros)
        {
            if (livros == null)
                throw new OrdenacaoException("Conjunto nulo de livros.");

            var list = livros.ToList();
            if (list.Count == 0 || _criteria.Count == 0)
                return list;

            var compareInfo = new CultureInfo("pt-BR").CompareInfo;

            Func<Livro, string> ByTitulo = b => b.Titulo ?? "";
            Func<Livro, string> ByAutor = b => b.Autor ?? "";
            Func<Livro, int> ByAno = b => b.Ano;

            IOrderedEnumerable<Livro>? ordered = null;

            foreach (var c in _criteria)
            {
                var prop = (c.Property ?? "").Trim().ToLowerInvariant();

                if (prop == "titulo" || prop == "título")
                {
                    ordered = ordered == null
                        ? (c.Direction == SortDirection.Asc
                            ? list.OrderBy(ByTitulo, new StringCultureComparer(compareInfo))
                            : list.OrderByDescending(ByTitulo, new StringCultureComparer(compareInfo)))
                        : (c.Direction == SortDirection.Asc
                            ? ordered.ThenBy(ByTitulo, new StringCultureComparer(compareInfo))
                            : ordered.ThenByDescending(ByTitulo, new StringCultureComparer(compareInfo)));
                }
                else if (prop == "autor")
                {
                    ordered = ordered == null
                        ? (c.Direction == SortDirection.Asc
                            ? list.OrderBy(ByAutor, new StringCultureComparer(compareInfo))
                            : list.OrderByDescending(ByAutor, new StringCultureComparer(compareInfo)))
                        : (c.Direction == SortDirection.Asc
                            ? ordered.ThenBy(ByAutor, new StringCultureComparer(compareInfo))
                            : ordered.ThenByDescending(ByAutor, new StringCultureComparer(compareInfo)));
                }
                else if (prop == "ano" || prop == "edição" || prop == "edicao")
                {
                    ordered = ordered == null
                        ? (c.Direction == SortDirection.Asc ? list.OrderBy(ByAno) : list.OrderByDescending(ByAno))
                        : (c.Direction == SortDirection.Asc ? ordered.ThenBy(ByAno) : ordered.ThenByDescending(ByAno));
                }
                else
                {
                    // Propriedade desconhecida: ignora.
                }
            }

            return ordered != null ? ordered.ToList() : list;
        }

        /// <summary>Comparador de strings culture-aware (ignora acentos/maiúsculas).</summary>
        private sealed class StringCultureComparer : IComparer<string>
        {
            private readonly CompareInfo _ci;
            public StringCultureComparer(CompareInfo ci) => _ci = ci;
            public int Compare(string? x, string? y) =>
                _ci.Compare(x ?? "", y ?? "", CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace);
        }
    }
}
