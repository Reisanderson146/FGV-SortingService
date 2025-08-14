using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using SortingServiceLib.Models;
using SortingServiceLib.Services;

namespace FGV.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                var jsonPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                Console.WriteLine($"Lendo configuração em: {jsonPath}");
                if (!File.Exists(jsonPath))
                {
                    Console.WriteLine("ERRO: appsettings.json não encontrado. Abra as Propriedades e marque 'Copy always'.");
                    Pausa(); return;
                }

                var json = File.ReadAllText(jsonPath);
                var root = JsonDocument.Parse(json).RootElement;

                if (!root.TryGetProperty("Sorting", out var sortingEl))
                {
                    Console.WriteLine("ERRO: JSON sem a seção 'Sorting'.");
                    Pausa(); return;
                }

                var config = JsonSerializer.Deserialize<SortingConfig>(
                    sortingEl.GetRawText(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                ) ?? new SortingConfig();

                var service = new SortingService(config.Criteria);

                var livros = new List<Livro>
                {
                    new() { Titulo = "Java How to Program", Autor = "Deitel & Deitel", Ano = 2007 },
                    new() { Titulo = "Patterns of Enterprise Application Architecture", Autor = "Martin Fowler", Ano = 2002 },
                    new() { Titulo = "Head First Design Patterns", Autor = "Elisabeth Freeman", Ano = 2004 },
                    new() { Titulo = "Internet & World Wide Web: How to Program", Autor = "Deitel & Deitel", Ano = 2007 }
                };

                var ordenados = service.SortLivros(livros);

                Console.WriteLine("\nLivros ordenados:");
                foreach (var l in ordenados)
                    Console.WriteLine($"- {l.Titulo} | {l.Autor} | {l.Ano}");

                Pausa();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERRO inesperado:");
                Console.WriteLine(ex.Message);
                Pausa();
            }
        }

        static void Pausa()
        {
            Console.WriteLine("\nPressione ENTER para sair...");
            Console.ReadLine();
        }
    }
}
