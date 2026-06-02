using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.ViewModels;
using InffoEventos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using InffoEventos.Security;
using InffoEventos.Helpers;

namespace InffoEventos.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IAuthRepository _authRepository;
         private readonly PasswordService _passwordService;

        public UsuarioService(IUsuarioRepository usuarioRepository, IAuthRepository authRepository, PasswordService passwordService)
        {
            _usuarioRepository = usuarioRepository;
            _authRepository = authRepository;
            _passwordService = passwordService;
        }
        public async Task<ResultadoOperacion<UsuarioDetalleVM?>> ObtenerUsuarioPorId(int id)
        {
            var resultado =await _usuarioRepository.ObtenerUsuarioPorId(id);
            if(resultado == null)
            {
                return ResultadoOperacion<UsuarioDetalleVM?>.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            UsuarioDetalleVM vm = new UsuarioDetalleVM
            {
                IdUsuario = resultado.idUsuario,
                Nombre = resultado.nombre,
                Apellido = resultado.apellido,
                Email = resultado.email,
                Telefono = resultado.telefono,
                NombreOrganizacion = resultado.nombreOrganizacion,
                Logo = resultado.logo,
                Banner = resultado.banner,
                Rol = resultado.Rol?.nombre ?? "",
                FechaRegistro = resultado.fechaRegistro
            };
           
            return ResultadoOperacion<UsuarioDetalleVM?>.Ok(vm);
        }
        public async Task<ResultadoOperacion<UsuarioEditarVM?>> ObtenerUsuarioPorIdEdit(int id)
        {
            var resultado =await _usuarioRepository.ObtenerUsuarioPorId(id);
            if(resultado == null)
            {
                return ResultadoOperacion<UsuarioEditarVM?>.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            UsuarioEditarVM vm = new UsuarioEditarVM
            {
                IdUsuario = resultado.idUsuario,
                Nombre = resultado.nombre,
                Apellido = resultado.apellido,
                Email = resultado.email,
                Telefono = resultado.telefono,
                NombreOrganizacion = resultado.nombreOrganizacion
                
            };
           
            return ResultadoOperacion<UsuarioEditarVM?>.Ok(vm);
        }

        public async Task<ResultadoOperacion> EditarUsuario(UsuarioEditarVM model,int id)
        {
            if(model.IdUsuario != id)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
            }
            Usuario? usuario = await _usuarioRepository
                .ObtenerUsuarioPorId(model.IdUsuario);

            if (usuario == null)
            {
                return ResultadoOperacion.Fail(
                    MensajesSistema.ObjetoNoEncontrado);
            }
            if (usuario.email != model.Email)
            {
                bool existeEmail = await _authRepository
                    .ExisteEmail(model.Email);

                if (existeEmail)
                {
                    return ResultadoOperacion.Fail(
                        MensajesSistema.EmailYaRegistrado);
                }
            }
            usuario.nombre = model.Nombre;
            usuario.apellido = model.Apellido;
            usuario.email = model.Email;
            usuario.telefono = model.Telefono;
            usuario.nombreOrganizacion = model.NombreOrganizacion;
            await _usuarioRepository.GuardarCambios();
            
           
            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        }
         public async Task<ResultadoOperacion> EditarPassword(UsuarioEditarPasswordVM model,int id)
        {
            if(model.IdUsuario != id)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
            }
            Usuario? usuario = await _usuarioRepository
                .ObtenerUsuarioPorId(model.IdUsuario);

            if (usuario == null)
            {
                return ResultadoOperacion.Fail(
                    MensajesSistema.ObjetoNoEncontrado);
            }
            if(model.IdUsuario!= id)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
            }
            var okPaswword= _passwordService.VerifyPassword(model.PasswordActual, usuario.claveHash);
            if (!okPaswword)            {
                return ResultadoOperacion.Fail(MensajesSistema.UsuarioClaveIncorrecta);
            }
            var nuevoHash = _passwordService.HashPassword(model.NuevaPassword);

            usuario.claveHash = nuevoHash;
            await _usuarioRepository.GuardarCambios();
            
           
            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        }
        public async Task<ResultadoOperacion> ActualizarLogo(IFormFile logo, int idUsuario,int idClaim)
        {
            Usuario? usuario = await _usuarioRepository.ObtenerUsuarioPorId(idUsuario);
            if (usuario == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }

            if (idUsuario != idClaim)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
            }
              var validacion = ImagenHelper.ValidarImagen(logo);

            if (!validacion.Exito)
            {
                return ResultadoOperacion.Fail(
                    validacion.Mensaje ?? "Archivo no válido. Asegúrese de que el archivo sea una imagen y no exceda el tamaño permitido.");
            }
            string nombreArchivo = $"logo-{usuario.idUsuario}";

            var resultadoImagen = await ImagenHelper.ActualizarImagenAsync(
                                                    usuario.logo,
                                                    logo,
                                                    Rutas.PERFILES,
                                                    nombreArchivo,
                                                    TipoImagen.Perfil);
            if (!resultadoImagen.Exito)
                {
                    return ResultadoOperacion.Fail(
                        resultadoImagen.Mensaje ?? MensajesSistema.ErrorAlGuardar);
                }

            usuario.logo = resultadoImagen.Datos;                                        

            await _usuarioRepository.GuardarCambios();
            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        }
    }
}