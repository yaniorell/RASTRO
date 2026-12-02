using Rastro.API.Middleware;

namespace Rastro.API.Extensions;

public static class ApplicationBuilderExtensions
{
    public static WebApplication UseRastroPipeline(this WebApplication app)
    {
        app.UseMiddleware<GlobalExceptionMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "RASTRO API v1");
                options.RoutePrefix = "swagger";
            });
        }

        app.UseCors(ServiceCollectionExtensions.CorsPolicyName);

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        return app;
    }
}
