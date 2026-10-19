using InffoEventos.ViewModels;
using InffoEventos.Models;
using InffoEventos.Enums;

namespace InffoEventos.Services.Interfaces
{
    public interface IEventoService
    {
        Task<ResultadoOperacion<int>> CrearBorradorAsync(
            EventoCrearVM vm);
        Task<ResultadoOperacion<List<Evento>>> ObtenerEventosPorOrganizador();
        Task<ResultadoOperacion<Evento>> ObtenerEventoCompleto(int idEvento);
        Task<ResultadoOperacion<EventoPublicoVM>> ObtenerEventoPublico(string slug);
        Task<ResultadoOperacion<List<Evento>>> ObtenerEventos(EstadoEvento? estado,
        bool? vencidosEliminables);
        Task<ResultadoOperacion> ActualizarBanner(
            int idUsuario,
            IFormFile banner
            );
        Task<ResultadoOperacion<DatosGeneralesActualizadosDTO>> ActualizarDatosGeneralesEvento(DatosGeneralesEventoVM vm);
        Task<ResultadoOperacion<DescripcionActualizadaDTO>> ActualizarDescripcionEvento(DescripcionEventoVM vm);
        Task<ResultadoOperacion<ReglasIngresoActualizadaDTO>> ActualizarReglasIngresoEvento(ReglasIngresoVM vm);
        Task<ResultadoOperacion<AccesibilidadActualizadaDTO>> ActualizarAccesibilidadEvento(AccesibilidadVM vm);
        Task<ResultadoOperacion<InformacionEntradasActualizadaDTO>> ActualizarInformacionEntradasEvento(InformacionEntradasVM vm);
        Task<ResultadoOperacion<ContactoEventoActualizdoDTO>> ActualizarContactoEvento(ContactoEventoVM vm);
        Task<ResultadoOperacion<UbicacionActualizdaDTO>> ActualizarUbicacionEvento(UbicacionVM vm);

        Task<ResultadoOperacion> ActualizarEstadoEvento(EventoModificarEstadoVM vm);
        Task<ResultadoOperacion> PublicarEvento(int idEvento);     
        }
}