using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.DTOs;
using InffoEventos.Enums;
using InffoEventos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Services
{
    public class PagoEventoService : IPagoEventoService
    {
        private readonly IPagoEventoRepository _pagoEventoRepository;
        private readonly IPromocionRepository _promocionRepository;
         private readonly IPromocionService _promocionService;
        private readonly AppDbContext _context;
         private readonly IUsuarioActualService _usuarioActual;
        private readonly IEventoRepository _eventoRepository;
        private readonly ITipoPagoEventoService _tipoPagoEventoService;

        public PagoEventoService(IPagoEventoRepository pagoEventoRepository,
        IPromocionRepository promocionRepository,
        IPromocionService promocionService,
        AppDbContext context,
        IUsuarioActualService usuarioActual,
        IEventoRepository eventoRepository,
        ITipoPagoEventoService tipoPagoEventoService)
        {
            _pagoEventoRepository = pagoEventoRepository;
            _promocionRepository = promocionRepository;
             _promocionService = promocionService;
            _context = context;
            _usuarioActual = usuarioActual;
            _eventoRepository = eventoRepository;
            _tipoPagoEventoService = tipoPagoEventoService;
        }
        public async Task<ResultadoOperacion> CrearPagoEvento(PagoEvento model)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var resultadoEvento = await ValidarEventoAsync(model.idEvento);
            if (!resultadoEvento.Exito)
                return ResultadoOperacion.Fail(resultadoEvento.Mensaje !);

            var resultadoTipoPago = await ValidarTipoPagoAsync(model.idTipoPago);
            if (!resultadoTipoPago.Exito)
                return ResultadoOperacion.Fail(resultadoTipoPago.Mensaje !);

            var resultadoPromocion = await AplicarPromocionAsync(model, resultadoTipoPago.Datos!);

            if (!resultadoPromocion.Exito)
                return ResultadoOperacion.Fail(resultadoPromocion.Mensaje!);

            ConfigurarPago(model);
            if (model.factura)
            {
                if (model.DatosFacturacion == null)
                {
                    return ResultadoOperacion.Fail(
                        "Debe ingresar los datos de facturación.");
                }

                _context.DatosFacturacion.Add(model.DatosFacturacion);
            }
             else
            {
                model.DatosFacturacion = null;
                model.idDatosFacturacion = null;
            }

            ActualizarEvento(resultadoEvento.Datos!, resultadoTipoPago.Datos!);

            _context.PagoEvento.Add(model);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        }
        public async Task<ResultadoOperacion<List<PagoEvento>>> ObtenerTodosPagosEvento(bool? factura,
        
        bool? facturaEntregada , EstadoPago? estado)
        {
            List<PagoEvento> pagos;
            if (factura.HasValue)
            {
                if (factura.Value)
                    pagos = await _pagoEventoRepository.ObtenerRequiereFacturacion();
                else
                    pagos = await _pagoEventoRepository.ObtenerNoRequiereFacturacion();
            }
            else if(facturaEntregada.HasValue)
            {
                if (facturaEntregada.Value)
                    pagos = await _pagoEventoRepository.ObtenerFacturaEntregada();
                else
                    pagos = await _pagoEventoRepository.ObtenerFacturaNoEntregada();
            }
            else if(estado.HasValue)
            {
                pagos = await _pagoEventoRepository.ObtenerPorEstadoFactura(estado.Value);
            }
            else
            {
                pagos = await _pagoEventoRepository.ObtenerTodosPagosEventos();
            }

            if (pagos == null ||pagos.Count == 0)
                return ResultadoOperacion<List<PagoEvento>>.Fail(MensajesSistema.ObjetoNoEncontrado);

            return ResultadoOperacion<List<PagoEvento>>.Ok(pagos);
        }
        public async Task<ResultadoOperacion<PagoEvento>> ObtenerPagoEventoPorId(int idPago)
        {
            var pago = await _pagoEventoRepository.ObtenerPagoEventoPorId(idPago);
            if (pago == null)
                return ResultadoOperacion<PagoEvento>.Fail(MensajesSistema.ObjetoNoEncontrado);

            return ResultadoOperacion<PagoEvento>.Ok(pago);
        }
        public async Task<ResultadoOperacion<PagoEvento>> ModificarPagoEvento(int idPago)
        {
            var pago = await _pagoEventoRepository.ObtenerPagoEventoPorId(idPago);
            if (pago == null)
                return ResultadoOperacion<PagoEvento>.Fail(MensajesSistema.ObjetoNoEncontrado);
            if(!pago.factura)
                return ResultadoOperacion<PagoEvento>.Fail(MensajesSistema.InconvenientePago);
             pago.facturaEntregada = true;

            var actualizado = await _pagoEventoRepository.ActualizarPagoEvento(pago);

            if (!actualizado)
                return ResultadoOperacion<PagoEvento>.Fail(
                    MensajesSistema.InconvenientePago);    

                    return ResultadoOperacion<PagoEvento>.Ok(pago);
        }
        private async Task<ResultadoOperacion<Evento>> ValidarEventoAsync(int idEvento)
        {
            var evento = await _eventoRepository.ObtenerEventoCompleto(idEvento);

            if (evento == null)
                return ResultadoOperacion<Evento>.Fail(MensajesSistema.InconvenientePago);

            if (evento.idUsuario != _usuarioActual.IdUsuario)
                return ResultadoOperacion<Evento>.Fail(MensajesSistema.NoAutorizado);

            if (evento.estadoEvento == EstadoEvento.Cancelado)
                return ResultadoOperacion<Evento>.Fail(MensajesSistema.InconvenientePago);

            

            return ResultadoOperacion<Evento>.Ok(evento);
        }
        private async Task<ResultadoOperacion<TipoPagoEvento>> ValidarTipoPagoAsync(int idTipoPago)
        {
            var resultado = await _tipoPagoEventoService.ObtenerTipoPagoEventoPorId(idTipoPago);

            if (!resultado.Exito || resultado.Datos == null)
                return ResultadoOperacion<TipoPagoEvento>.Fail(MensajesSistema.InconvenientePago);

            if (!resultado.Datos.Activo)
                return ResultadoOperacion<TipoPagoEvento>.Fail(MensajesSistema.InconvenientePago);

            return ResultadoOperacion<TipoPagoEvento>.Ok(resultado.Datos);
        }
        private async Task <ResultadoOperacion> AplicarPromocionAsync(
            PagoEvento model,
            TipoPagoEvento tipoPago)
        {
            /*if(model.importeOriginal != tipoPago.Precio)
                    return ResultadoOperacion.Fail(MensajesSistema.InconvenientePago);*/
            model.importeOriginal = tipoPago.Precio;

            if (string.IsNullOrWhiteSpace(model.CodigoPromocion))
            {
                model.idPromocion = null;
                model.importeDescuento = 0;
                model.importeFinal = tipoPago.Precio;

                return ResultadoOperacion.Ok();
            }

            var resultado =
                await _promocionService.ObtenerPromocionValida(model.CodigoPromocion);

            if (!resultado.Exito || resultado.Datos == null)
                return ResultadoOperacion.Fail(MensajesSistema.InconvenientePago);

            var promocion = resultado.Datos;
            if(model.idPromocion != promocion.IdPromocion)
                 return ResultadoOperacion.Fail(MensajesSistema.InconvenientePago);
            model.idPromocion = promocion.IdPromocion;

            model.importeDescuento = Math.Round(
                model.importeOriginal *
                promocion.PorcentajeDescuento / 100m, 2);

            model.importeFinal =
                model.importeOriginal - model.importeDescuento;

            promocion.CantidadUsos++;
            return ResultadoOperacion.Ok();
        }
        private static void ConfigurarPago(PagoEvento model)
        {
            model.fechaPago = DateTime.Now;

            model.estadoPago =
                model.importeFinal == 0
                    ? EstadoPago.Aprobado
                    : EstadoPago.Pendiente;
        }
        private static void ActualizarEvento(
            Evento evento,
            TipoPagoEvento tipoPago)
        {
            var ahora = DateTime.Now;

            if (evento.estadoEvento == EstadoEvento.Borrador)
            {
                evento.fechaInicioPublicacion = ahora;
                evento.fechaFinPublicacion = ahora.AddMonths(
                    tipoPago.CantidadMeses);
                evento.estadoEvento =
                EstadoEvento.PendientePublicacion;    
            }
            else if (evento.estadoEvento == EstadoEvento.Publicado||
             evento.estadoEvento== EstadoEvento.PendientePublicacion ||
             evento.estadoEvento== EstadoEvento.Vencido)
            {
                evento.fechaFinPublicacion = (
                    evento.fechaFinPublicacion.HasValue &&
                    evento.fechaFinPublicacion.Value > ahora
                        ? evento.fechaFinPublicacion.Value
                        : ahora
                ).AddMonths(tipoPago.CantidadMeses);
            }

            
        }

    }
}