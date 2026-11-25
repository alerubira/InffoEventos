
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
           var excepcion = ex;

            while (excepcion != null)
            {
                _logger.LogError(
                    "Excepción interna {TipoError}: {Mensaje}",
                    excepcion.GetType().Name,
                    excepcion.Message);

                excepcion = excepcion.InnerException;
            }
            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();
            context.Response.Redirect("/Home/Error");
        }
    }
}