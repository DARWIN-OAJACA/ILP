
namespace SistemaILP.Finanzas.CentroCostoXPorcentajeCuenta.Models.Entities;

public class CentroCosto
{
    public int CentroCostoId { get; set; }
    public string CentroCostoCodigo { get; set; } = string.Empty; // mapea a columna CentroCosto
    public string Nombre { get; set; } = string.Empty;
    public int EstadoId { get; set; }
}
