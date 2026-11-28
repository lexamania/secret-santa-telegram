using SecretSanta.Localization.Localizers;
using SecretSanta.TelegramApi.Extensions;
using SecretSanta.TelegramApi.Models;
using SecretSanta.TelegramApi.Services;
using SecretSanta.TelegramApi.TestData;

namespace SecretSanta.TelegramApi.Endpoints;

public static class MiniAppApi
{
    extension(IEndpointRouteBuilder app)
    {
        public void UseEndpoints()
        {
            app.MapGet("/api/health", HealthCheck);
            app.MapGet("/api/localization", GetLocalization);
            app.MapGet("/api/rooms", GetRooms);
        }

        public void UseTestEndpoints()
        {
            app.MapGet("/api/health", HealthCheck);
            app.MapGet("/api/localization", GetLocalization);
            app.MapGet("/api/rooms", () => Results.Ok(ApiTestData.GetRooms()));
        }
    }

    private static IResult HealthCheck()
        => Results.Ok(new { status = "ok" });

    private static IResult GetLocalization(string? language, WebAppLocalizer localizer)
        => Results.Ok(localizer.GetStrings(language));

    private static async Task<IResult> GetRooms(
        HttpContext context,
        RoomsService roomsService,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.GetRoomsAsync(context.GetTelegramInitData(), cancellationToken);

        return result.Status switch
        {
            ServiceResultStatus.Success => Results.Ok(result.Value),
            ServiceResultStatus.NotFound => Results.NotFound(new { error = result.Error }),
            ServiceResultStatus.Conflict => Results.Conflict(new { error = result.Error }),
            ServiceResultStatus.Invalid => Results.BadRequest(new { error = result.Error }),
            _ => throw new InvalidOperationException($"Unexpected rooms result status: {result.Status}.")
        };
    }

}
