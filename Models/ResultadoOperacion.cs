namespace InffoEventos.Models
{
    public class ResultadoOperacion
    {
        public bool Exito { get; set; }
        public string? Mensaje { get; set; }

        public static ResultadoOperacion Ok(string? mensaje = null)
        {
            return new ResultadoOperacion
            {
                Exito = true,
                Mensaje = mensaje
            };
        }

        public static ResultadoOperacion Fail(string mensaje)
        {
            return new ResultadoOperacion
            {
                Exito = false,
                Mensaje = mensaje
            };
        }
    }

    public class ResultadoOperacion<T> : ResultadoOperacion
    {
        public T? Datos { get; set; }

        public static ResultadoOperacion<T> Ok(T datos, string? mensaje = null)
        {
            return new ResultadoOperacion<T>
            {
                Exito = true,
                Datos = datos,
                Mensaje = mensaje
            };
        }

        public static new ResultadoOperacion<T> Fail(string mensaje)
        {
            return new ResultadoOperacion<T>
            {
                Exito = false,
                Mensaje = mensaje
            };
        }
    }
}