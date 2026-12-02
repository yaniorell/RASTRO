using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Rastro.API.Middleware;
using Rastro.API.Shared.Exceptions;

namespace Rastro.Tests.Unit;

public sealed class GlobalExceptionMiddlewareTests
{
    private sealed class FakeHostEnvironment(string environmentName) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = environmentName;
        public string ApplicationName { get; set; } = "Rastro.Tests";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    [Fact]
    public async Task InvokeAsync_WhenForbiddenException_ShouldReturn403ProblemDetails()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        context.Request.Path = "/api/v1/test";

        var middleware = new GlobalExceptionMiddleware(
            _ => throw new ForbiddenException("Sin acceso a la organización."),
            NullLogger<GlobalExceptionMiddleware>.Instance,
            new FakeHostEnvironment(Environments.Production));

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
        Assert.StartsWith("application/problem+json", context.Response.ContentType);

        context.Response.Body.Position = 0;
        var problem = await JsonSerializer.DeserializeAsync<ProblemDetails>(context.Response.Body);
        Assert.NotNull(problem);
        Assert.Equal(StatusCodes.Status403Forbidden, problem.Status);
        Assert.Equal("Sin acceso a la organización.", problem.Detail);
    }

    [Fact]
    public async Task InvokeAsync_WhenUnhandledExceptionInProduction_ShouldHideInternalMessage()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        var middleware = new GlobalExceptionMiddleware(
            _ => throw new InvalidOperationException("Sensitive SQL error detail"),
            NullLogger<GlobalExceptionMiddleware>.Instance,
            new FakeHostEnvironment(Environments.Production));

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);

        context.Response.Body.Position = 0;
        var problem = await JsonSerializer.DeserializeAsync<ProblemDetails>(context.Response.Body);
        Assert.NotNull(problem);
        Assert.DoesNotContain("Sensitive SQL error detail", problem.Detail);
    }
}
