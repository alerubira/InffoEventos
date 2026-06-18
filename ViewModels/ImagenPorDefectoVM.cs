using System.ComponentModel.DataAnnotations;
using InffoEventos.Enums;
using Microsoft.AspNetCore.Http;

namespace InffoEventos.ViewModels
{
    public class ImagenPorDefectoViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un tipo de imagen.")]
        public TipoImagen TipoImagen { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una imagen.")]
        public IFormFile Imagen { get; set; } = null!;
        public string? RutaActual { get; set; }
    }
}