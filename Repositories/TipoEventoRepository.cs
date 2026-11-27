using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.ViewModels;
using InffoEventos.Enums;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class TipoEventoRepository : ITipoEventoRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TipoEventoRepository> _logger;

        public TipoEventoRepository(AppDbContext context, ILogger<TipoEventoRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
         public async Task<List<TipoEvento>?> ObtenerTiposEvento()
        {
            return await _context.TipoEvento.ToListAsync();
        }
        public async Task<TipoEvento?> ObtenerTipoEventoPorId(int id)
        {
            return await _context.TipoEvento.FindAsync(id);
        }
        public async Task<TipoEvento?> CrearTipoEvento(TipoEvento model)
        {
            var tipoEvento = new TipoEvento
            {
                nombre = model.nombre
            };

            _context.TipoEvento.Add(tipoEvento);
            await _context.SaveChangesAsync();
            return tipoEvento;
        }
        public async Task<TipoEvento?> EditarTipoEvento(TipoEvento model)
        {

            _context.TipoEvento.Update(model);
            await _context.SaveChangesAsync();
            return model;
        }
        public async Task<Boolean> EliminarTipoEvento(int id)
        {
            var tipoEventoExistente = await _context.TipoEvento.FindAsync(id);
            if (tipoEventoExistente == null)
            {
                return false;
            }

            _context.TipoEvento.Remove(tipoEventoExistente);
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                 "Error al eliminar el TipoEvento con ID {Id}", id);
                return false;
            }
           
        }
        public async Task<Boolean> existeNombre(string nombre)
        {
            return await _context.TipoEvento.AnyAsync(te => te.nombre == nombre);
        }
      public async Task<List<TipoEventoFiltroVM>> ObtenerTiposEventoConCantidadAsync()
        {
            var tiposEvento = await _context.TipoEvento
                .Select(te => new TipoEventoFiltroVM
                {
                    IdTipoEvento = te.idTipoEvento,
                    Nombre = te.nombre,

                    CantidadEventos = _context.Evento.Count(e =>
                        e.idTipoEvento == te.idTipoEvento &&
                        e.estadoEvento == EstadoEvento.Publicado
                    )
                })
                .ToListAsync();

            return tiposEvento;
        }

    }
}
              