using BCrypt.Net;

namespace InffoEventos.Security
{
    public class PasswordService
    {
        private const int WorkFactor = 12;
        // Hashear contraseña
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
        }

        // Verificar contraseña
        public bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}