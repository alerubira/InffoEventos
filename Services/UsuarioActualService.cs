using System.Security.Claims;

public class UsuarioActualService : IUsuarioActualService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    

    public UsuarioActualService(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int? IdUsuario
    {
        get
        {
            string? valor = _httpContextAccessor
                .HttpContext?
                .User?
                .FindFirst(ClaimTypes.NameIdentifier)?
                .Value;

            return int.TryParse(valor, out int id)
                ? id
                : null;
        }
    }

    public string? Email =>
        _httpContextAccessor
            .HttpContext?
            .User?
            .FindFirst(ClaimTypes.Email)?
            .Value;

    public int? IdRol
    {
        get
        {
            string? valor = _httpContextAccessor
                .HttpContext?
                .User?
                .FindFirst(ClaimTypes.Role)?
                .Value;

            return int.TryParse(valor, out int idRol)
                ? idRol
                : null;
        }
    }
}