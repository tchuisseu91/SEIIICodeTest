using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging;
using NSubstitute;
using SEIIICodeTest.API.Infrastructure.Middleware;
namespace SEIIICodeTest.API.Tests.Infrastructure.Middleware
{
    public class ExceptionHandlingMiddlewareTests
    {
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private RequestDelegate next;
        private readonly ExceptionHandlingMiddleware _sut;

        public ExceptionHandlingMiddlewareTests()
        {
            _logger = Substitute.For<ILogger<ExceptionHandlingMiddleware>>();
            next = _ => throw new InvalidOperationException("bad operation");
            _sut = new ExceptionHandlingMiddleware(next, _logger);
        }

        [Fact]
        public async Task InvokeAsync_WhenNextThrows_ThenWritesProblemDetailsAndDoesNotRethrow()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Request.Method = "GET";
            context.Request.Path = "/api/test";
            context.Response.Body = new MemoryStream();

            // Act
            await _sut.InvokeAsync(context);

            // Assert
            Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
            Assert.Equal("application/problem+json", context.Response.ContentType);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            using var sr = new StreamReader(context.Response.Body);
            var body = await sr.ReadToEndAsync();

            Assert.Contains("An unexpected error occurred.", body);
            Assert.Contains("/api/test", body); // Instance/path included
            Assert.Contains(context.TraceIdentifier, body); // traceId included in extensions

            // Verify logger received an error-level log
            _logger.Received().Log(
                LogLevel.Error,
                Arg.Any<EventId>(),
                Arg.Any<object>(),
                Arg.Any<Exception>(),
                Arg.Any<Func<object, Exception?, string>>());
        }

        [Fact]
        public async Task InvokeAsync_WhenResponseHasStarted_ThenLogsWarningAndRethrows()
        {
            // Arrange
            var logger = Substitute.For<ILogger<ExceptionHandlingMiddleware>>();
            RequestDelegate next = _ => throw new InvalidOperationException("boom");
            var middleware = new ExceptionHandlingMiddleware(next, logger);

            var context = new DefaultHttpContext();

            // Replace IHttpResponseFeature with a test implementation that allows setting HasStarted.
            context.Features.Set<IHttpResponseFeature>(new TestHttpResponseFeature { HasStarted = true });

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => middleware.InvokeAsync(context));

            // Verify a warning about response already started was logged
            logger.Received().Log(
                LogLevel.Warning,
                Arg.Any<EventId>(),
                Arg.Any<object>(),
                Arg.Any<Exception>(),
                Arg.Any<Func<object, Exception?, string>>());
        }

        // Small test helper that implements IHttpResponseFeature with a settable HasStarted.
        private class TestHttpResponseFeature : IHttpResponseFeature
        {
            public bool HasStarted { get; set; }

            public int StatusCode { get; set; } = StatusCodes.Status200OK;

            public string? ReasonPhrase { get; set; }

            public IHeaderDictionary Headers { get; } = new HeaderDictionary();

            public Stream Body { get; set; } = Stream.Null;
            IHeaderDictionary IHttpResponseFeature.Headers { get => Headers; set => throw new NotImplementedException(); }

            public void OnCompleted(Func<object, Task> callback, object state)
            {
                throw new NotImplementedException();
            }

            public void OnStarting(Func<object, Task> callback, object state)
            {
                throw new NotImplementedException();
            }

            public Task StartAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        }
    }
}
