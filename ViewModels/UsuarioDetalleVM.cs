namespace InffoEventos.ViewModels
{
    public class UsuarioDetalleVM
    {
        public int IdUsuario { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Telefono { get; set; }

        public string? NombreOrganizacion { get; set; }

        public string? Logo { get; set; }

        public string? Banner { get; set; }

        public string Rol { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }
        public string BannerMostrar =>
        string.IsNullOrEmpty(Banner)
            ? $"/{Rutas.IMG_BANNER_PRODUCTORA_DEFAULT}"
            : Banner;
        }
}