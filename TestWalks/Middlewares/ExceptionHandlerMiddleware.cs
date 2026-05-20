using System.Net;

namespace TestWalks.Middlewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly ILogger<ExceptionHandlerMiddleware> logger;
        private readonly RequestDelegate next;

        public ExceptionHandlerMiddleware(ILogger<ExceptionHandlerMiddleware> logger,
            RequestDelegate next)
        {
            this.logger = logger;
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next(httpContext);
            }
            catch (Exception ex)
            {
                var errorId = Guid.NewGuid();

                //Log this exception
                logger.LogError(ex, $"{errorId} : {ex.Message}");

                //Return A Custom Error Response
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                httpContext.Response.ContentType = "application/json";   //what is this one ? why we are using it ?:ContentType tells the client what type of data the server is sending.
                                                                         //why exactly  like this one ? :The response will be JSON.
                                                                         //Other examples: "text/html" → HTML page
                                                                         //"text/plain" → plain text
                                                                         //"application/xml" → XML

                var error = new
                {
                    Id = errorId,
                    ErrorMessage = "Something went wrong ! We are looking into resolving this "
                };

                await httpContext.Response.WriteAsJsonAsync(error);  //what is thios one ? Why we are  writing it like this one ? 
            }
        }
    }


}
