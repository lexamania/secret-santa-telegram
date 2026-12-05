using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.FileProviders;

using SecretSanta.TelegramApi.Middleware;
using SecretSanta.TelegramApi.TestData;

namespace SecretSanta.TelegramApi.Extensions;

public static class ApplicationBuilderExtensions
{
    public static WebApplication UseTelegramApi(this WebApplication app)
    {
        app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
        {
            var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
            var logger = context.RequestServices
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger("SecretSanta.TelegramApi");

            logger.LogError(
                exception,
                "Unhandled exception processing {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "An unexpected error occurred."
            });
        }));

        var webRootPath = Path.Combine(AppContext.BaseDirectory, "wwwroot");
        var webRootProvider = new PhysicalFileProvider(webRootPath);

        app.UseDefaultFiles(new DefaultFilesOptions
        {
            FileProvider = webRootProvider
        });
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = webRootProvider
        });

        if (app.Environment.IsDevelopment())
            app.UseMiddleware<TestTelegramInitDataMiddleware>();
        else
            app.UseMiddleware<TelegramInitDataMiddleware>();

        app.MapControllers();

        return app;
    }
}
