public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleException(context, ex);
        }
    }

    private static async Task HandleException(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = 500;

        var response = new
        {
            Exito = false,
            Mensaje = MapearError(ex)
        };

        await context.Response.WriteAsJsonAsync(response);
    }

    private static string MapearError(Exception ex)
    {
        if (ex.Message.Contains("UNIQUE"))
            return "El email ya está registrado.";

        return $"Ocurrió un error inesperado.//{ex.Message}//{ex.StackTrace}";
    }
}