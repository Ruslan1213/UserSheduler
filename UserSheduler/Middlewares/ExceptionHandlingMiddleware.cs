using Common.Exceprions;

namespace UserSheduler.Middlewares;
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception ex) when (ex is ApplicationValidationException || ex is NotFoundException || ex is BadRequestException)
        {
            _logger.LogWarning(ex, "Handled domain exception");

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = ex switch
            {
                ApplicationValidationException => StatusCodes.Status422UnprocessableEntity,
                NotFoundException => StatusCodes.Status404NotFound,
                BadRequestException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status400BadRequest
            };

            var response = new
            {
                error = ex.Message,
                statusCode = context.Response.StatusCode
            };

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
