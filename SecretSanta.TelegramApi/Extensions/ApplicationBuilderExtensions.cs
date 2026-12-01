using Microsoft.Extensions.FileProviders;

using SecretSanta.TelegramApi.Endpoints;
using SecretSanta.TelegramApi.Middleware;

namespace SecretSanta.TelegramApi.Extensions;

public static class ApplicationBuilderExtensions
{
    public static WebApplication UseTelegramApi(this WebApplication app)
    {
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
        {
            app.UseTestEndpoints();
        }
        else
        {
            app.UseMiddleware<TelegramInitDataMiddleware>();
            app.UseEndpoints();
        }

        return app;
    }
}
