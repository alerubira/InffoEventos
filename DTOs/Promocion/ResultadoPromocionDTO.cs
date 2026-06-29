public class ResultadoPromocionDTO
{
    public bool Exito { get; set; }

    public string Mensaje { get; set; } = string.Empty;

    public int IdPromocion { get; set; }

    public decimal PorcentajeDescuento { get; set; }

    public decimal ImporteOriginal { get; set; }

    public decimal ImporteDescuento { get; set; }

    public decimal ImporteFinal { get; set; }
}