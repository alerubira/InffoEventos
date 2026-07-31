using InffoEventos.Models;
namespace InffoEventos.ViewModels
{
public class AuspicianteIndexVM
{
    public int IdEvento { get; set; }

    public int CantidadAuspiciantes { get; set; }

    public int CapacidadAuspiciantes { get; set; }

    public List<Auspiciante> Auspiciantes { get; set; } = new();
    public bool PuedeAgregarAuspiciante =>
    CantidadAuspiciantes < CapacidadAuspiciantes;

}
}