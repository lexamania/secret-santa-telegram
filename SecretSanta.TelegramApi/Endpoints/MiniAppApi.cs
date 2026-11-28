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
            app.MapGet("/api/rooms/{roomId:guid}", GetRoom);
        }

        public void UseTestEndpoints()
        {
            app.MapGet("/api/health", HealthCheck);
            app.MapGet("/api/localization", GetLocalization);
            app.MapGet("/api/rooms", () => Results.Ok(ApiTestData.GetRooms()));
            app.MapGet("/api/rooms/{roomId:guid}", (Guid roomId) =>
                ApiTestData.GetRoom(roomId) is { } room
                    ? Results.Ok(room)
                    : Results.NotFound(new { error = "Room not found." }));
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
        var result = await roomsService.GetRoomsAsync(
            context.GetTelegramInitData().User.Id,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> GetRoom(
        Guid roomId,
        HttpContext context,
        RoomsService roomsService,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.GetRoomAsync(
            roomId,
            context.GetTelegramInitData().User.Id,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static IResult ToHttpResult<T>(ServiceResult<T> result)
    {
        return result.Status switch
        {
            ServiceResultStatus.Success => Results.Ok(result.Value),
            ServiceResultStatus.NotFound => Results.NotFound(new { error = result.Error }),
            ServiceResultStatus.Conflict => Results.Conflict(new { error = result.Error }),
            ServiceResultStatus.Invalid => Results.BadRequest(new { error = result.Error }),
            _ => throw new InvalidOperationException($"Unexpected service result status: {result.Status}.")
        };
    }

}
