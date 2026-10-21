using Microsoft.EntityFrameworkCore;
using InffoEventos.Data;
using InffoEventos.Enums;
using InffoEventos.Helpers;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using InffoEventos.Services.Interfaces;
using InffoEventos.Constants;
using InffoEventos.ViewModels;

namespace InffoEventos.Services
{
    public class EventoService : IEventoService
    {
        private readonly AppDbContext _context;
        private readonly IEventoRepository _eventoRepository;
        private readonly IUbicacionRepository _ubicacionRepository;
        private readonly IUsuarioActualService _usuarioActual;
         private readonly ITipoEventoService _tipoEventoService;
         private readonly IEnviarNotificacionEstadoEventoService _enviarNotificacionEstado;


        public EventoService(
            AppDbContext context,
            IEventoRepository eventoRepository,
            IUbicacionRepository ubicacionRepository,
            IUsuarioActualService usuarioActual,
            ITipoEventoService tipoEventoService,
            IEnviarNotificacionEstadoEventoService enviarNotificacionEstado)
        {
            _context = context;
            _eventoRepository = eventoRepository;
            _ubicacionRepository = ubicacionRepository;
            _usuarioActual = usuarioActual;
            _tipoEventoService = tipoEventoService;
            _enviarNotificacionEstado = enviarNotificacionEstado;
        }

        public async Task<ResultadoOperacion<int>> CrearBorradorAsync(
         EventoCrearVM vm)
        {
            var idUsuario = _usuarioActual.IdUsuario;
            if (idUsuario == null)
            {
                return ResultadoOperacion<int>.Fail(
                    MensajesSistema.ObjetoNoEncontrado);
            }
            if (vm.fechaEvento.Date < DateTime.Today)
                {
                    return ResultadoOperacion<int>.Fail(
                        "La fecha del evento no puede ser anterior a la fecha actual.");
                }
            var tipoEvento = await _tipoEventoService.ObtenerTipoEventoPorId(vm.idTipoEvento);
            if (!tipoEvento.Exito || tipoEvento.Datos == null)
            {
                return ResultadoOperacion<int>.Fail(
                    "El tipo de evento seleccionado no es válido.");
            }
            await using var transaccion =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var ubicacion =
                    await _ubicacionRepository.BuscarAsync(
                        vm.nombreLugar,
                        vm.direccion,
                        vm.ciudad,
                        vm.provincia,
                        vm.pais);

                if (ubicacion == null)
                {
                    ubicacion = new Ubicacion
                    {
                        nombreLugar = vm.nombreLugar,
                        direccion = vm.direccion,
                        ciudad = vm.ciudad,
                        provincia = vm.provincia,
                        pais = vm.pais
                    };

                    await _ubicacionRepository.CrearAsync(ubicacion);

                    await _context.SaveChangesAsync();
                }

                var slug = await GenerarSlugUnicoAsync(vm.titulo);

                var evento = new Evento
                {
                    titulo = vm.titulo,
                    slug = slug,
                    idTipoEvento = vm.idTipoEvento,
                    idUsuario = (int)idUsuario,
                    idUbicacion = ubicacion.idUbicacion,
                    fechaEvento = vm.fechaEvento,
                    estadoEvento = EstadoEvento.Borrador
                };

                await _eventoRepository.CrearAsync(evento);

                await _context.SaveChangesAsync();

                await transaccion.CommitAsync();

                return ResultadoOperacion<int>.Ok(
                    evento.idEvento,
                    MensajesSistema.EXITO);
            }
            catch (Exception ex)
            {
                await transaccion.RollbackAsync();

                return ResultadoOperacion<int>.Fail(
                    MensajesSistema.ErrorAlGuardar + ": " + ex.Message);
            }
        }
        public async Task<ResultadoOperacion<EventoPublicoVM>> ObtenerEventoPublico(string slug)
        {
            var evento = await _eventoRepository.ObtenerPorSlugAsync(slug);
            if (evento == null)
            {
                return ResultadoOperacion<EventoPublicoVM>.Fail(
                    MensajesSistema.ObjetoNoEncontrado);
            }
           var vm = new EventoPublicoVM
            {
                IdEvento=evento.idEvento,
                Titulo = evento.titulo,
                Slug = evento.slug,
                FechaEvento = evento.fechaEvento,
                HoraEvento = evento.horaEvento,
                PrecioEntrada = evento.precioEntrada,
                TipoEvento = evento.TipoEvento?.nombre ?? string.Empty,
                ImagenPrincipal = evento.imagenPrincipal,
                Descripcion = evento.descripcion,
                ReglasIngreso = evento.reglasIngreso,
                Accesibilidad = evento.accesibilidad,
                LugarVenta = evento.lugarVenta,
                InformacionContacto = evento.informacionContacto,
                RedesSociales = evento.redesSociales,
                SitioWeb = evento.sitioWeb,

                Ubicacion = new UbicacionPublicaVM
                {
                    NombreLugar = evento.Ubicacion?.nombreLugar ?? string.Empty,
                    Direccion = evento.Ubicacion?.direccion ?? string.Empty,
                    Ciudad = evento.Ubicacion?.ciudad ?? string.Empty,
                    Provincia = evento.Ubicacion?.provincia ?? string.Empty,
                    Pais = evento.Ubicacion?.pais ?? string.Empty,
                    Latitud = evento.Ubicacion?.latitud,
                    Longitud = evento.Ubicacion?.longitud
                },
                Usuario = new UsuarioDetalleVM
                {
                    Nombre = evento.Usuario?.nombre ?? string.Empty,
                    Apellido= evento.Usuario?.apellido ?? string.Empty,
                    Email = evento.Usuario?.email ?? string.Empty,
                    Telefono=evento.Usuario?.telefono ?? string.Empty,
                    Banner = evento.Usuario?.banner ?? string.Empty,
                    Logo = evento.Usuario?.logo ?? string.Empty,
                    NombreOrganizacion = evento.Usuario?.nombreOrganizacion ?? string.Empty
                },

                Auspiciantes = evento.Auspiciantes
                    .Select(a => new AuspiciantePublicoVM
                    {
                        Nombre = a.nombre,
                        DatosComplementarios = a.datosComplementarios,
                        Imagen = a.imagen
                    })
                    .ToList(),

                Notificaciones = evento.Notificaciones
                    .OrderByDescending(n => n.fecha)
                    .Select(n => new NotificacionPublicaVM
                    {
                        Mensaje = n.mensaje,
                        Fecha = n.fecha
                    })
                    .ToList()
            };
            
            return ResultadoOperacion<EventoPublicoVM>.Ok(vm);
        }
        private async Task<string> GenerarSlugUnicoAsync(string titulo)
        {
            var slugBase = SlugHelper.GenerarSlug(titulo);

            var slug = slugBase;
            var contador = 1;

            while (await _eventoRepository.ExisteSlugAsync(slug))
            {
                slug = $"{slugBase}-{contador}";
                contador++;
            }

            return slug;
        }
        public async Task<ResultadoOperacion<List<Evento>>> ObtenerEventosPorOrganizador()
        {
                var idUsuario = _usuarioActual.IdUsuario;
                if (idUsuario == null)
                {
                    return ResultadoOperacion<List<Evento>>.Fail(
                        MensajesSistema.NoAutorizado);
                }
                var eventos = await _eventoRepository.ObtenerPorOrganizador((int)idUsuario);
                return ResultadoOperacion<List<Evento>>.Ok(eventos);
          
        }
        public async Task<ResultadoOperacion<Evento>> ObtenerEventoCompleto(int idEvento)
        {
            var evento = await _eventoRepository.ObtenerEventoCompleto(idEvento);
            if (evento == null)
            {
                return ResultadoOperacion<Evento>.Fail(
                    MensajesSistema.ObjetoNoEncontrado);
            }
            return ResultadoOperacion<Evento>.Ok(evento);
        }
        public async Task<ResultadoOperacion<List<Evento>>> ObtenerEventos(EstadoEvento? estado
        ,bool? vencidosEliminables)
        {
             List<Evento> eventos;
            if(estado != null)
            {
                eventos = await  _eventoRepository.ObtenerEventosPorEstadoAsync((EstadoEvento)estado);
                if(eventos==null )
                {
                    return ResultadoOperacion<List<Evento>>.Fail(
                        MensajesSistema.ObjetoNoEncontrado);
                }
                if (eventos.Count == 0)
                {
                    return ResultadoOperacion<List<Evento>>.Ok(new List<Evento>());
                }
            }
            else if(vencidosEliminables == true)
            {
                 eventos = await  _eventoRepository.ObtenerEventosVencidosEliminablesAsync();
                if(eventos==null )
                {
                    return ResultadoOperacion<List<Evento>>.Fail(
                        MensajesSistema.ObjetoNoEncontrado);
                }
                 if (eventos.Count == 0)
                {
                    return ResultadoOperacion<List<Evento>>.Ok(new List<Evento>());
                }
            }
            else
            {
                 eventos = await  _eventoRepository.ObtenerEventosAsync();
                if(eventos==null )
                {
                    return ResultadoOperacion<List<Evento>>.Fail(
                        MensajesSistema.ObjetoNoEncontrado);
                }
                 if (eventos.Count == 0)
                {
                    return ResultadoOperacion<List<Evento>>.Ok(new List<Evento>());
                }
                
            }
            

            return ResultadoOperacion<List<Evento>>.Ok(eventos);
        }
        public async Task<ResultadoOperacion> ActualizarBanner( int idEvento,IFormFile banner)
        {
           var valid = await ValidarActualizacion(idEvento);
           if (!valid.Exito)
            {
                return ResultadoOperacion.Fail(valid.Mensaje!);
            }
            var evento = valid.Datos!;
            var validacion = ImagenHelper.ValidarImagen(banner);

            if (!validacion.Exito)
            {
                return ResultadoOperacion.Fail(
                    validacion.Mensaje ?? "Archivo no válido. Asegúrese de que el archivo sea una imagen y no exceda el tamaño permitido.");
            }
            string nombreArchivo = $"banner-{evento.idEvento}";

            var resultadoImagen = await ImagenHelper.ActualizarImagenAsync(
                                                    evento.imagenPrincipal,
                                                    banner,
                                                    Rutas.EVENTOS,
                                                    nombreArchivo,
                                                    TipoImagen.BannerEvento);
            if (!resultadoImagen.Exito)
                {
                    return ResultadoOperacion.Fail(
                        resultadoImagen.Mensaje ?? MensajesSistema.ErrorAlGuardar);
                }

            evento.imagenPrincipal = resultadoImagen.Datos;                                        

            await _eventoRepository.ActualizarEventoAsync(evento);
            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        }
        public async Task<ResultadoOperacion<DatosGeneralesActualizadosDTO>> ActualizarDatosGeneralesEvento(DatosGeneralesEventoVM vm)
        {
            var valid = await ValidarActualizacion(vm.idEvento, permitirVencido: true);
            if (!valid.Exito)
            {
                return ResultadoOperacion<DatosGeneralesActualizadosDTO>.Fail(valid.Mensaje!);
            }
            var evento = valid.Datos!;
            if (vm.fechaEvento.Date < DateTime.Today)
                {
                    return ResultadoOperacion<DatosGeneralesActualizadosDTO>.Fail(
                        "La fecha del evento no puede ser anterior a la fecha actual.");
                }
           
            if(evento.estadoEvento==EstadoEvento.Vencido)
            {
                evento.fechaEvento = vm.fechaEvento;
                 await _eventoRepository.ActualizarEventoAsync(evento);
                return ResultadoOperacion<DatosGeneralesActualizadosDTO>.Ok(new DatosGeneralesActualizadosDTO
                {
                    Titulo = evento.titulo,
                    Slug = evento.slug,
                    FechaEvento = evento.fechaEvento,
                    HoraEvento = evento.horaEvento,
                    PrecioEntrada = evento.precioEntrada,
                    IdTipoEvento = evento.idTipoEvento,
                    TipoEvento = evento.TipoEvento?.nombre ?? string.Empty
                });

            } 
             if(vm.precioEntrada < 0)
                {
                    return ResultadoOperacion<DatosGeneralesActualizadosDTO>.Fail(
                        "El precio de entrada no puede ser negativo.");
                }
            if(vm.idTipoEvento!=evento.idTipoEvento)
                {
                    var tipoEvento = await _tipoEventoService.ObtenerTipoEventoPorId(vm.idTipoEvento);
                    if (!tipoEvento.Exito || tipoEvento.Datos == null)
                    {
                        return ResultadoOperacion<DatosGeneralesActualizadosDTO>.Fail(
                            "El tipo de evento seleccionado no es válido.");
                    }
                }
            if(vm.titulo != evento.titulo)
                {
                    var slug = await GenerarSlugUnicoAsync(vm.titulo);
                    evento.slug = slug;
                }
            evento.titulo = vm.titulo;
            evento.idTipoEvento = vm.idTipoEvento;
            evento.fechaEvento = vm.fechaEvento;
            evento.horaEvento = vm.horaEvento;
            evento.precioEntrada = vm.precioEntrada;

            await _eventoRepository.ActualizarEventoAsync(evento);
            return ResultadoOperacion<DatosGeneralesActualizadosDTO>.Ok(new DatosGeneralesActualizadosDTO
            {
                Titulo = evento.titulo,
                Slug = evento.slug,
                FechaEvento = evento.fechaEvento,
                HoraEvento = evento.horaEvento,
                PrecioEntrada = evento.precioEntrada,
                IdTipoEvento = evento.idTipoEvento,
                TipoEvento = evento.TipoEvento?.nombre ?? string.Empty
            });
        }
        public async Task<ResultadoOperacion<DescripcionActualizadaDTO>> ActualizarDescripcionEvento(DescripcionEventoVM vm)
        {
            var valid = await ValidarActualizacion(vm.idEvento);
            if (!valid.Exito)
            {
                return ResultadoOperacion<DescripcionActualizadaDTO>.Fail(valid.Mensaje!);
            }
            var evento = valid.Datos!;
            evento.descripcion = vm.descripcion;
            await _eventoRepository.ActualizarEventoAsync(evento);
            return ResultadoOperacion<DescripcionActualizadaDTO>.Ok(new DescripcionActualizadaDTO
            {
                Descripcion = evento.descripcion
            });
        }
        public async Task<ResultadoOperacion<ReglasIngresoActualizadaDTO>> ActualizarReglasIngresoEvento(ReglasIngresoVM vm)
        {
            var valid = await ValidarActualizacion(vm.idEvento);
            if (!valid.Exito)
            {
                return ResultadoOperacion<ReglasIngresoActualizadaDTO>.Fail(valid.Mensaje!);
            }
            var evento = valid.Datos!;
            evento.reglasIngreso = vm.reglasIngreso;
            await _eventoRepository.ActualizarEventoAsync(evento);
            return ResultadoOperacion<ReglasIngresoActualizadaDTO>.Ok(new ReglasIngresoActualizadaDTO
            {
                ReglasIngreso = evento.reglasIngreso
            });
        }
        public async Task<ResultadoOperacion<AccesibilidadActualizadaDTO>> ActualizarAccesibilidadEvento(AccesibilidadVM vm)
        {
            var valid = await ValidarActualizacion(vm.idEvento);
            if (!valid.Exito)
            {
                return ResultadoOperacion<AccesibilidadActualizadaDTO>.Fail(valid.Mensaje!);
            }
            var evento = valid.Datos!;
            evento.accesibilidad = vm.accesibilidad;
            await _eventoRepository.ActualizarEventoAsync(evento);
            return ResultadoOperacion<AccesibilidadActualizadaDTO>.Ok(new AccesibilidadActualizadaDTO
            {
                Accesibilidad = evento.accesibilidad
            });
        }
        public async Task<ResultadoOperacion<InformacionEntradasActualizadaDTO>> ActualizarInformacionEntradasEvento(InformacionEntradasVM vm)
        {
            var valid = await ValidarActualizacion(vm.idEvento);
            if (!valid.Exito)
            {
                return ResultadoOperacion<InformacionEntradasActualizadaDTO>.Fail(valid.Mensaje!);
            }
            var evento = valid.Datos!;
            evento.lugarVenta = vm.lugarVenta;
            evento.precioEntrada = vm.precioEntrada;
            await _eventoRepository.ActualizarEventoAsync(evento);
            return ResultadoOperacion<InformacionEntradasActualizadaDTO>.Ok(new InformacionEntradasActualizadaDTO
            {
                LugarVenta = evento.lugarVenta,
                PrecioEntrada = evento.precioEntrada
            });
        }
        public async Task<ResultadoOperacion<ContactoEventoActualizdoDTO>> ActualizarContactoEvento(ContactoEventoVM vm)
        {
            var valid = await ValidarActualizacion(vm.idEvento);
            if (!valid.Exito)
            {
                return ResultadoOperacion<ContactoEventoActualizdoDTO>.Fail(valid.Mensaje!);
            }
            var evento = valid.Datos!;
            evento.informacionContacto = vm.informacionContacto;
            evento.redesSociales = vm.redesSociales;
            evento.sitioWeb = vm.sitioWeb;
            await _eventoRepository.ActualizarEventoAsync(evento);
            return ResultadoOperacion<ContactoEventoActualizdoDTO>.Ok(new ContactoEventoActualizdoDTO
            {
                informacionContacto = evento.informacionContacto,
                redesSociales = evento.redesSociales,
                sitioWeb = evento.sitioWeb
            });
        }
       public async Task<ResultadoOperacion<UbicacionActualizdaDTO>> ActualizarUbicacionEvento(UbicacionVM vm)
        {
            var valid = await ValidarActualizacion(vm.idEvento);
            if (!valid.Exito)
            {
                return ResultadoOperacion<UbicacionActualizdaDTO>.Fail(valid.Mensaje!);
            }

            var evento = valid.Datos!;

            if (evento.idUbicacion != vm.idUbicacion)
            {
                return ResultadoOperacion<UbicacionActualizdaDTO>.Fail(
                    "La ubicación del evento ha cambiado. Recargue la página e intente nuevamente.");
            }

            var ubicacionActual =
                await _ubicacionRepository.ObtenerPorIdAsync(evento.idUbicacion);

            if (ubicacionActual == null)
            {
                return ResultadoOperacion<UbicacionActualizdaDTO>.Fail(
                    "No se encontró la ubicación del evento.");
            }

            // Si no cambió ningún dato, no hacemos nada.
            if (ubicacionActual.nombreLugar == vm.nombreLugar &&
                ubicacionActual.direccion == vm.direccion &&
                ubicacionActual.ciudad == vm.ciudad &&
                ubicacionActual.provincia == vm.provincia &&
                ubicacionActual.pais == vm.pais)
            {
                return ResultadoOperacion<UbicacionActualizdaDTO>.Ok(
                    new UbicacionActualizdaDTO
                    {
                        idUbicacion = ubicacionActual.idUbicacion,
                        nombreLugar = ubicacionActual.nombreLugar,
                        direccion = ubicacionActual.direccion,
                        ciudad = ubicacionActual.ciudad,
                        provincia = ubicacionActual.provincia,
                        pais = ubicacionActual.pais
                    });
            }

            await using var transaccion =
                await _context.Database.BeginTransactionAsync();

            // Buscar si ya existe una ubicación con esos datos.
            var ubicacionExistente = await _ubicacionRepository.BuscarAsync(
                vm.nombreLugar,
                vm.direccion,
                vm.ciudad,
                vm.provincia,
                vm.pais);

            if (ubicacionExistente != null)
            {
                // Solo reasignar si es otra ubicación.
                if (ubicacionExistente.idUbicacion != evento.idUbicacion)
                {
                    evento.idUbicacion = ubicacionExistente.idUbicacion;
                    await _eventoRepository.ActualizarEventoAsync(evento);
                }
            }
            else
            {
                var cantidadEventos =
                    await _eventoRepository.ContarEventosPorUbicacionAsync(
                        ubicacionActual.idUbicacion);

                if (cantidadEventos == 1)
                {
                    // Solo este evento utiliza la ubicación.
                    // Se corrige la ubicación existente.

                    ubicacionActual.nombreLugar = vm.nombreLugar;
                    ubicacionActual.direccion = vm.direccion;
                    ubicacionActual.ciudad = vm.ciudad;
                    ubicacionActual.provincia = vm.provincia;
                    ubicacionActual.pais = vm.pais;

                    await _ubicacionRepository.ActualizarAsync(ubicacionActual);
                }
                else
                {
                    // La ubicación está compartida.
                    // Se crea una nueva.

                    var nuevaUbicacion = new Ubicacion
                    {
                        nombreLugar = vm.nombreLugar,
                        direccion = vm.direccion,
                        ciudad = vm.ciudad,
                        provincia = vm.provincia,
                        pais = vm.pais
                    };

                    await _ubicacionRepository.CrearAsync(nuevaUbicacion);

                    await _context.SaveChangesAsync();

                    evento.idUbicacion = nuevaUbicacion.idUbicacion;

                    await _eventoRepository.ActualizarEventoAsync(evento);
                }
            }

            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();

            return ResultadoOperacion<UbicacionActualizdaDTO>.Ok(
                new UbicacionActualizdaDTO
                {
                    idUbicacion = evento.idUbicacion,
                    nombreLugar = vm.nombreLugar,
                    direccion = vm.direccion,
                    ciudad = vm.ciudad,
                    provincia = vm.provincia,
                    pais = vm.pais
                });
        }
        public async Task<ResultadoOperacion> ActualizarEstadoEvento(EventoModificarEstadoVM vm)
        {
           
            if (!Enum.IsDefined(vm.estadoEvento))
            {
                return ResultadoOperacion.Fail("El estado del evento no es válido.");
            }
            var evento = await _eventoRepository.ObtenerEventoCompleto(vm.idEvento);
            if (evento == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            if (evento.Usuario == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            if(vm.estadoEvento == EstadoEvento.Eliminado && evento.estadoEvento == EstadoEvento.VencidoNotificadoPreEliminacion)
            {
                var eliminar = await EliminarEvento(evento);
                if (!eliminar.Exito)
                {
                    return ResultadoOperacion.Fail(eliminar.Mensaje!);
                }
            }else if (vm.estadoEvento == EstadoEvento.Eliminado)
            {
                return ResultadoOperacion.Fail("No se puede eliminar un evento que no ha sido notificado");
            }
            else
            {
                 evento.estadoEvento=vm.estadoEvento;
                var edit=await _eventoRepository.ActualizarEventoAsync(evento);
                if (!edit)
                {
                    return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
                }
            }
           
            
            var enviarEmail= await _enviarNotificacionEstado.EnviarNotificacionOrganizadorAsync(
                evento.titulo,evento.estadoEvento,evento.Usuario.email,vm.motivoVencimiento);
            if (!enviarEmail.Exito)
            {
                 return ResultadoOperacion.Fail("El estado del evento se modificó correctamente, " +
            "pero no fue posible enviar la notificación al organizador.");
            }

            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        }
        public async Task<ResultadoOperacion> PublicarEvento(int idEvento)
        {
            var valid = await ValidarActualizacion(idEvento,permitirVencido:true);
            if (!valid.Exito)
            {
                return ResultadoOperacion.Fail(valid.Mensaje!);
            }
            var evento = valid.Datos!;
            if (evento.estadoEvento == EstadoEvento.Publicado)
            {
                return ResultadoOperacion.Fail("El evento ya está publicado.");
            }
            if(evento.estadoEvento == EstadoEvento.Cancelado)
            {
                return ResultadoOperacion.Fail("No se puede publicar un evento cancelado.");
            }
           
            if(evento.fechaEvento.Date < DateTime.Today)
            {
                return ResultadoOperacion.Fail("No se puede publicar un evento cuya fecha ya ha pasado.");
            }
            if(evento.fechaFinPublicacion.HasValue && evento.fechaFinPublicacion.Value.Date < DateTime.Today)
            {
                return ResultadoOperacion.Fail("No se puede publicar un evento cuya fecha de fin de publicación ya ha pasado.");
            }
            evento.estadoEvento = EstadoEvento.Publicado;
            await _eventoRepository.ActualizarEventoAsync(evento);
            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        }
        private async Task<ResultadoOperacion<Evento>> ValidarActualizacion(int idEvento,
        bool permitirVencido = false)
        {
             Evento? evento = await _eventoRepository.ObtenerEventoCompleto(idEvento);
            if (evento == null )
            {
                return ResultadoOperacion<Evento>.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            if( evento.estadoEvento == EstadoEvento.Cancelado|| 
             (!permitirVencido && evento.estadoEvento == EstadoEvento.Vencido)
            ||evento.estadoEvento == EstadoEvento.Suspendido_Momentaneamente ||
              evento.estadoEvento == EstadoEvento.Eliminado)
            {
                return ResultadoOperacion<Evento>.Fail("El Estado Actual de su Evento le impide Actualizar");
            }

            if (evento.idUsuario != _usuarioActual.IdUsuario)
            {
                return ResultadoOperacion<Evento>.Fail(MensajesSistema.NoAutorizado);
            }
            return ResultadoOperacion<Evento>.Ok(evento);

        }
        private async Task<ResultadoOperacion> EliminarEvento(Evento evento)
        {
              // Eliminar imagen principal del evento
            var eliminarImagen = ImagenHelper.EliminarImagen(evento.imagenPrincipal);

            if (!eliminarImagen.Exito)
            {
                return eliminarImagen;
            }

            // Eliminar imágenes de los auspiciantes
            foreach (var auspiciante in evento.Auspiciantes)
            {
                var eliminarImagenAuspiciante =
                    ImagenHelper.EliminarImagen(auspiciante.imagen);

                if (!eliminarImagenAuspiciante.Exito)
                {
                    return eliminarImagenAuspiciante;
                }
            }
            // 3. Transacción para modificar la base de datos
            await using var transaccion =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Limpiar los campos innecesarios
                evento.precioEntrada = null;
                evento.lugarVenta = null;
                evento.descripcion = null;
                evento.imagenPrincipal = null;
                evento.reglasIngreso = null;
                evento.accesibilidad = null;
                evento.informacionContacto = null;
                evento.redesSociales = null;
                evento.sitioWeb = null;
                evento.horaEvento = null;
                evento.fechaInicioPublicacion = null;
                evento.fechaFinPublicacion = null;

                // Cambiar el estado
                evento.estadoEvento = EstadoEvento.Eliminado;

                // Eliminar los auspiciantes de la base de datos
                _context.Auspiciante.RemoveRange(evento.Auspiciantes);
                // Eliminar las notificaciones del evento
                _context.Notificacion.RemoveRange(evento.Notificaciones);

                // Guardar todos los cambios
                await _context.SaveChangesAsync();

                // Confirmar la transacción
                await transaccion.CommitAsync();

                return ResultadoOperacion.Ok(MensajesSistema.EXITO);
            }
            catch
            {
                await transaccion.RollbackAsync();

                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlEliminar);
            }
        }

    }
}
