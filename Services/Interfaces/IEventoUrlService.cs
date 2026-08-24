using InffoEventos.ViewModels;
using InffoEventos.Models;
namespace InffoEventos.Services.Interfaces
{
public interface IEventoUrlService
{
    ResultadoOperacion<string> GenerarEnlaceEvento(string slug);
}
}