
namespace SistemaILP.Finanzas.CentroCostoXPorcentajeCuenta.Models.Dtos;

public class CentroCostoPctListFilter
{
    public string? CentroCostoTexto { get; set; }
    public string? GrupoTexto { get; set; }
    public bool? SoloActivos { get; set; } = true;
    public bool? Recibe { get; set; }
    public bool? Reparte { get; set; }
    public int? Mes { get; set; }
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
    public decimal? PorcFijoMin { get; set; }
    public decimal? PorcFijoMax { get; set; }
    public decimal? PorcVarMin { get; set; }
    public decimal? PorcVarMax { get; set; }
    public string SortBy { get; set; } = "CentroCostoNombre";
    public bool SortDesc { get; set; } = false;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
