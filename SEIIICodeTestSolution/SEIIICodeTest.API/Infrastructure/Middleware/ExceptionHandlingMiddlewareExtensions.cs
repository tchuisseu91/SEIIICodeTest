namespace SEIIICodeTest.API.Infrastructure.Middleware
{
    public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder app)
          => app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}
