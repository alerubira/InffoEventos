using InffoEventos.Models;
public interface IRepositorioAuth
{
    // USUARIO
    Task<Usuario?> ObtenerUsuarioPorEmail(string email);

    Task<Usuario?> ObtenerUsuarioPorId(int id);

    Task<bool> ExisteEmail(string email);

    Task AgregarUsuario(Usuario usuario);

    // TOKEN RECUPERACIÓN CONTRASEÑA
    Task AgregarTokenRecuperacion(PasswordResetToken token);

    Task<PasswordResetToken?> ObtenerTokenValido(string token);

    Task MarcarTokenComoUsado(PasswordResetToken token);

    // PERSISTENCIA
    Task GuardarCambios();
}