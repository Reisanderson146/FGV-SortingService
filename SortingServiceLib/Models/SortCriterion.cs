namespace SortingServiceLib.Models
{
    /// <summary>Um critério: qual propriedade ordenar e em qual direção.</summary>
    public class SortCriterion
    {
        public string Property { get; set; } = "";  // "Titulo", "Autor" ou "Ano"
        public SortDirection Direction { get; set; } = SortDirection.Asc;
    }
}
