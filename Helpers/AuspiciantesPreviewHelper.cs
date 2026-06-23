using InffoEventos.Models;
using InffoEventos.Constants;
public static class AuspiciantesPreviewHelper
{
    public static List<Auspiciante> Obtener()
    {
        return new List<Auspiciante>
    {
        new()
        {
            nombre = "Espacio Publicitario Disponible",
            datosComplementarios = "Tu marca puede acompañar este evento y llegar a nuevos asistentes.",
            imagen =Rutas.IMG_BANNER_AUSPICIANTE_DEFAULT_MOSTRAR
        },
        new()
        {
            nombre = "Potencia tu Visibilidad",
            datosComplementarios = "Destaca tu negocio apoyando eventos de tu comunidad.",
            imagen = Rutas.IMG_BANNER_AUSPICIANTE_DEFAULT_MOSTRAR
        },
        new()
        {
            nombre = "Sé Parte del Evento",
            datosComplementarios = "Promociona tus productos o servicios frente a una audiencia interesada.",
            imagen =Rutas.IMG_BANNER_AUSPICIANTE_DEFAULT_MOSTRAR
        },
        new()
        {
            nombre = "Oportunidad para Patrocinadores",
            datosComplementarios = "Incrementa el alcance de tu marca participando como auspiciante.",
            imagen =Rutas.IMG_BANNER_AUSPICIANTE_DEFAULT_MOSTRAR
        }
    };
    
    }
}