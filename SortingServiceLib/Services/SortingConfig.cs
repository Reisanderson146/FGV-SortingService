using System.Collections.Generic;
using SortingServiceLib.Models;

namespace SortingServiceLib.Services
{
    /// <summary>Configuração de ordenação lida do appsettings.json.</summary>
    public class SortingConfig
    {
        public List<SortCriterion> Criteria { get; set; } = new();
    }
}
