using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.DTOs;
using InffoEventos.Enums;
using InffoEventos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Services
{
    public class PagoAuspicianteService : IPagoAuspicianteService
    {
        private readonly IPagoAuspicianteRepository _pagoAuspicianteRepository;
        private readonly IPromocionRepository _promocionRepository;
         private readonly IPromocionService _promocionService;
        private readonly AppDbContext _context;
         private readonly IUsuarioActualService _usuarioActual;
        private readonly IEventoRepository _eventoRepository;
        private readonly ITipoPagoAuspicianteService _tipoPagoAuspicianteService;

        public PagoAuspicianteService(IPagoAuspicianteRepository pagoAuspicianteRepository,
        IPromocionRepository promocionRepository,
        IPromocionService promocionService,
        AppDbContext context,
        IUsuarioActualService usuarioActual,
        IEventoRepository eventoRepository,
        ITipoPagoAuspicianteService tipoPagoAuspicianteService)
        {
            _pagoAuspicianteRepository = pagoAuspicianteRepository;
            _promocionRepository = promocionRepository;
             _promocionService = promocionService;
            _context = context;
            _usuarioActual = usuarioActual;
            _eventoRepository = eventoRepository;
            _tipoPagoAuspicianteService = tipoPagoAuspicianteService;
        }
        public async Task<ResultadoOperacion> CrearPagoAuspiciante(PagoAuspiciante model)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var resultadoEvento = await ValidarEventoAsync(model.idEvento);
            if (!resultadoEvento.Exito)
                return ResultadoOperacion.Fail(resultadoEvento.Mensaje !);

            var resultadoTipoPago = await ValidarTipoPagoAsync(model.idTipoPagoAuspiciante);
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
           _context.PagoAuspiciante.Add(model);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        }
        public async  Task<ResultadoOperacion<int>> ObtenerCapacidadAuspiciantes(int idEvento)
        {
            var resultadoEvento = await ValidarEventoAsync(idEvento);
            if (!resultadoEvento.Exito)
                return ResultadoOperacion<int>.Fail(resultadoEvento.Mensaje !);
            var cantidadAuspiciantes =await _pagoAuspicianteRepository.ObtenerCapacidadAuspiciantesAsync(idEvento);
            return ResultadoOperacion<int>.Ok(cantidadAuspiciantes);  
        }
        public async Task<ResultadoOperacion<List<PagoAuspiciante>>> ObtenerTodosPagosAuspiciantes(
            bool? factura,
            bool? facturaEntregada,
            EstadoPago? estado 
        )
        {
             List<PagoAuspiciante> pagos;
            if (factura.HasValue)
            {
                if (factura.Value)
                    pagos = await _pagoAuspicianteRepository.ObtenerRequiereFacturacion();
                else
                    pagos = await _pagoAuspicianteRepository.ObtenerNoRequiereFacturacion();
            }
            else if(facturaEntregada.HasValue)
            {
                if (facturaEntregada.Value)
                    pagos = await _pagoAuspicianteRepository.ObtenerFacturaEntregada();
                else
                    pagos = await _pagoAuspicianteRepository.ObtenerFacturaNoEntregada();
            }
            else if(estado.HasValue)
            {
                pagos = await _pagoAuspicianteRepository.ObtenerPorEstadoFactura(estado.Value);
            }
            else
            {
                pagos = await _pagoAuspicianteRepository.ObtenerTodosPagosAuspiciante();
            }

            if (pagos == null ||pagos.Count == 0)
                return ResultadoOperacion<List<PagoAuspiciante>>.Fail(MensajesSistema.ObjetoNoEncontrado);

            return ResultadoOperacion<List<PagoAuspiciante>>.Ok(pagos);
        }
        public async Task<ResultadoOperacion<PagoAuspiciante>> ObtenerPagoAuspiciantePorId(int idPago)
        {
            var pago = await _pagoAuspicianteRepository.ObtenerPagoAuspiciantePorId(idPago);
            if (pago == null)
                return ResultadoOperacion<PagoAuspiciante>.Fail(MensajesSistema.ObjetoNoEncontrado);

            return ResultadoOperacion<PagoAuspiciante>.Ok(pago);
        }
        public async Task<ResultadoOperacion<PagoAuspiciante>> ModificarPagoAuspiciante(int idPago)
        {
            var pago = await _pagoAuspicianteRepository.ObtenerPagoAuspiciantePorId(idPago);
            if (pago == null)
                return ResultadoOperacion<PagoAuspiciante>.Fail(MensajesSistema.ObjetoNoEncontrado);
            if(!pago.factura)
                return ResultadoOperacion<PagoAuspiciante>.Fail(MensajesSistema.InconvenientePago);
             pago.facturaEntregada = true;

            var actualizado = await _pagoAuspicianteRepository.ActualizarPagoAuspiciante(pago);

            if (!actualizado)
                return ResultadoOperacion<PagoAuspiciante>.Fail(
                    MensajesSistema.InconvenientePago);    

                    return ResultadoOperacion<PagoAuspiciante>.Ok(pago);
        }
        private async Task<ResultadoOperacion<Evento>> ValidarEventoAsync(int idEvento)
        {
            var evento = await _eventoRepository.ObtenerEventoCompleto(idEvento);

            if (evento == null)
                return ResultadoOperacion<Evento>.Fail(MensajesSistema.InconvenientePago);

            if (evento.idUsuario != _usuarioActual.IdUsuario)
                return ResultadoOperacion<Evento>.Fail(MensajesSistema.NoAutorizado);
            var estadoEvento=evento.estadoEvento;    

            if (estadoEvento !=EstadoEvento.PendientePublicacion && estadoEvento!= EstadoEvento.Publicado)
                return ResultadoOperacion<Evento>.Fail(MensajesSistema.InconvenientePago);


            return ResultadoOperacion<Evento>.Ok(evento);
        }
        private async Task<ResultadoOperacion<TipoPagoAuspiciante>> ValidarTipoPagoAsync(int idTipoPago)
        {
            var resultado = await _tipoPagoAuspicianteService.ObtenerTipoPagoAuspiciantePorId(idTipoPago);

            if (!resultado.Exito || resultado.Datos == null)
                return ResultadoOperacion<TipoPagoAuspiciante>.Fail(MensajesSistema.InconvenientePago);

            if (!resultado.Datos.Activo)
                return ResultadoOperacion<TipoPagoAuspiciante>.Fail(MensajesSistema.InconvenientePago);

            return ResultadoOperacion<TipoPagoAuspiciante>.Ok(resultado.Datos);
        }
        private async Task <ResultadoOperacion> AplicarPromocionAsync(
            PagoAuspiciante model,
            TipoPagoAuspiciante tipoPago)
        {
           
            model.importeOriginal = tipoPago.Precio;

            if (string.IsNullOrWhiteSpace(model.CodigoPromocion))
            {
                model.idPromocion = null;
                model.importeDescuento = 0;
                model.importeFinal = model.importeOriginal;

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
        private static void ConfigurarPago(PagoAuspiciante model)
        {
            model.fechaPago = DateTime.Now;

            model.estadoPago =
                model.importeFinal == 0
                    ? EstadoPago.Aprobado
                    : EstadoPago.Pendiente;
        }
        /*private static void ActualizarEvento(
            Evento evento,
            TipoPagoAuspiciante tipoPago)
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
            else if (evento.estadoEvento == EstadoEvento.Publicado)
            {
                evento.fechaFinPublicacion =
                    (evento.fechaFinPublicacion ?? ahora)
                        .AddMonths(tipoPago.CantidadMeses);
            }

            
        }*/

    }
}