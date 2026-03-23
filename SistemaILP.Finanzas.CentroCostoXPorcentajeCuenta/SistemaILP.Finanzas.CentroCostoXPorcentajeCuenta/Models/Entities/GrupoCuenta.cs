
namespace SistemaILP.Finanzas.CentroCostoXPorcentajeCuenta.Models.Entities;

public class GrupoCuenta
{
    public int GrupoId { get; set; }
    public string GrupoCta { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int EstadoId { get; set; }
}
