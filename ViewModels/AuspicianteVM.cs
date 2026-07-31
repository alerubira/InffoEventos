using System.ComponentModel.DataAnnotations;

public class AuspicianteVM
{
    public int IdAuspiciante {get; set;}
    public int IdEvento { get; set; }

    [Required(ErrorMessage = "Debe ingresar un nombre.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(150, ErrorMessage = "Los datos complementarios no pueden superar los 150 caracteres.")]
    public string? DatosComplementarios { get; set; }
    public string? Imagen {get;set;}
    
    public IFormFile? BannerAuspiciante { get; set; }
}