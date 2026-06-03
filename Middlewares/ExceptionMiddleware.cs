using System.Net;
using System.Text.Json;

namespace HospitalAPI.Middlewares
{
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
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                var result = JsonSerializer.Serialize(new
                {
                    Status = 0,
                    Message = ex.Message
                });

                await context.Response.WriteAsync(result);
            }
        }
    }
}

