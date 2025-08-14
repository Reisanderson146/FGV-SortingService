using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SortingServiceLib.Models;
using SortingServiceLib.Services;
using SortingServiceLib.Exceptions;

namespace FGV.Tests
{
    [TestClass]
    public class SortingServiceTests
    {
        // ===== Dados de entrada (os 4 livros do enunciado) =====
        // Observação: usamos o Título para identificar os livros 1..4
        //   1: Java How to Program            (Deitel & Deitel, 2007)
        //   2: Patterns of Enterprise...      (Martin Fowler, 2002)
        //   3: Head First Design Patterns     (Elisabeth Freeman, 2004)
        //   4: Internet & WWW: How to Program (Deitel & Deitel, 2007)
        private static List<Livro> LivrosBase() => new()
        {
            new() { Titulo = "Java How to Program", Autor = "Deitel & Deitel", Ano = 2007 },                         // 1
            new() { Titulo = "Patterns of Enterprise Application Architecture", Autor = "Martin Fowler", Ano = 2002 },// 2
            new() { Titulo = "Head First Design Patterns", Autor = "Elisabeth Freeman", Ano = 2004 },                // 3
            new() { Titulo = "Internet & World Wide Web: How to Program", Autor = "Deitel & Deitel", Ano = 2007 }    // 4
        };

        // Converte a lista ordenada para a sequência “Livros X, Y, Z…”
        private static List<int> MapearIndices(List<Livro> ordenados)
        {
            var map = new Dictionary<string, int>
            {
                ["Java How to Program"] = 1,
                ["Patterns of Enterprise Application Architecture"] = 2,
                ["Head First Design Patterns"] = 3,
                ["Internet & World Wide Web: How to Program"] = 4
            };

            var result = new List<int>();
            foreach (var l in ordenados) result.Add(map[l.Titulo]);
            return result;
        }

        [TestMethod]
        public void CasoA_TituloAsc_AutorAsc__Esperado_3_4_1_2()
        {
            // Regras de ordenação (do enunciado): Título ascendente; Autor ascendente
            var criterios = new List<SortCriterion>
            {
                new() { Property = "Titulo", Direction = SortDirection.Asc },
                new() { Property = "Autor",  Direction = SortDirection.Asc }
            };
            var svc = new SortingService(criterios);

            var ordenados = svc.SortLivros(LivrosBase());
            var ordem = MapearIndices(ordenados);

            // Saída esperada: Livros 3, 4, 1, 2
            CollectionAssert.AreEqual(new List<int> { 3, 4, 1, 2 }, ordem);
        }

        [TestMethod]
        public void CasoB_TituloDesc_AnoDesc__Esperado_2_1_4_3()
        {
            // No PDF as linhas aparecem quebradas; aqui interpretamos:
            // "Título descendente" + "Edição (Ano) descendente".
            // Com comparação culture-aware padrão, o resultado esperado é: 2,1,4,3
            var criterios = new List<SortCriterion>
            {
                new() { Property = "Titulo", Direction = SortDirection.Desc },
                new() { Property = "Ano",    Direction = SortDirection.Desc }
            };
            var svc = new SortingService(criterios);

            var ordenados = svc.SortLivros(LivrosBase());
            var ordem = MapearIndices(ordenados);

            CollectionAssert.AreEqual(new List<int> { 2, 1, 4, 3 }, ordem);
        }

        [TestMethod]
        public void CasoC_AutorDesc_TituloAsc__Esperado_2_3_4_1()
        {
            // Regras: Autor descendente; Título ascendente.
            // Ordem esperada: 2 (Fowler) > 3 (Freeman) > 4,1 (Deitel&Deitel, por título asc: Internet, depois Java)
            var criterios = new List<SortCriterion>
            {
                new() { Property = "Autor",  Direction = SortDirection.Desc },
                new() { Property = "Titulo", Direction = SortDirection.Asc  }
            };
            var svc = new SortingService(criterios);

            var ordenados = svc.SortLivros(LivrosBase());
            var ordem = MapearIndices(ordenados);

            CollectionAssert.AreEqual(new List<int> { 2, 3, 4, 1 }, ordem);
        }

        [TestMethod]
        public void CasoNulo_DeveLancar_OrdenacaoException()
        {
            var criterios = new List<SortCriterion> { new() { Property = "Titulo", Direction = SortDirection.Asc } };
            var svc = new SortingService(criterios);

            Assert.ThrowsException<OrdenacaoException>(() => svc.SortLivros(null!));
        }

        [TestMethod]
        public void CasoConjuntoVazio_RetornaVazio()
        {
            var criterios = new List<SortCriterion> { new() { Property = "Titulo", Direction = SortDirection.Asc } };
            var svc = new SortingService(criterios);

            var ordenados = svc.SortLivros(new List<Livro>());

            Assert.AreEqual(0, ordenados.Count);
        }
    }
}
