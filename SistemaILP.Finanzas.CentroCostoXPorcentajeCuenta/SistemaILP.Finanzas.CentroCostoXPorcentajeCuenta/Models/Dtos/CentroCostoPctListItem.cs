
namespace SistemaILP.Finanzas.CentroCostoXPorcentajeCuenta.Models.Dtos;

public class CentroCostoPctListItem
{
    public int CtrCtoPctId { get; set; }
    public int CentroCostoId { get; set; }
    public string CentroCostoCodigo { get; set; } = string.Empty;
    public string CentroCostoNombre { get; set; } = string.Empty;
    public int GrupoId { get; set; }
    public string GrupoCodigo { get; set; } = string.Empty;
    public string GrupoNombre { get; set; } = string.Empty;
    public byte Mes { get; set; }
    public bool Recibe { get; set; }
    public bool Reparte { get; set; }
    public decimal PorcentajeFijo { get; set; }
    public decimal PorcentajeVar { get; set; }
    public int EstadoId { get; set; }
    public DateTime FechaMod { get; set; }
}
