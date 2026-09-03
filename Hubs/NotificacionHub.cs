using Microsoft.AspNetCore.SignalR;

namespace InffoEventos.Hubs
{
    public class NotificacionHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var idEvento = Context.GetHttpContext()?.Request.Query["idEvento"].ToString();

            if (int.TryParse(idEvento, out var eventoId) && eventoId > 0)
            {
                await Groups.AddToGroupAsync(
                    Context.ConnectionId,
                    ObtenerGrupoEvento(eventoId));
            }

            await base.OnConnectedAsync();
        }

        public static string ObtenerGrupoEvento(int idEvento) => $"evento-{idEvento}";
    }
}
