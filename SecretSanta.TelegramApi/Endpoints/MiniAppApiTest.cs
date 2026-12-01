using SecretSanta.Localization.Services;
using SecretSanta.TelegramApi.Models;
using SecretSanta.TelegramApi.TestData;

namespace SecretSanta.TelegramApi.Endpoints;

public static class MiniAppApiTest
{
    extension(IEndpointRouteBuilder app)
    {
        public void UseTestEndpoints()
        {
            var testLanguage = LanguageManager.Default;

            app.MapGet("/api/health", MiniAppApi.HealthCheck);
            app.MapGet("/api/localization", MiniAppApi.GetLocalization);
            app.MapGet("/api/languages", MiniAppApi.GetLanguages);
            app.MapPost("/api/session", () =>
                Results.Ok(new { registered = true, language = testLanguage }));
            app.MapPut("/api/session/language", (MiniAppApi.LanguageRequest request) =>
            {
                var language = LanguageManager.ConvertLanguageToSystem(request.Language);
                if (language is null || !LanguageManager.Supported.Contains(language))
                {
                    return Results.BadRequest(new { error = "Unsupported language." });
                }

                testLanguage = language;
                return Results.Ok(new { language });
            });
            app.MapGet("/api/rooms", () => Results.Ok(ApiTestData.GetRooms()));
            app.MapPost("/api/rooms", (MiniAppApi.CreateRoomRequest request) =>
            {
                if (request.Title is not { Length: > 0 and <= 4096 }
                    || request.Description is not { Length: > 0 and <= 4096 }
                    || request.AdminName is not { Length: > 0 and <= 4096 })
                {
                    return Results.BadRequest(new { error = "Enter valid room details." });
                }

                return Results.Ok(ApiTestData.CreateRoom(
                    request.Title.Trim(),
                    request.Description.Trim(),
                    request.AdminName.Trim()));
            });
            app.MapDelete("/api/rooms/{roomId:guid}", (Guid roomId) =>
                ApiTestData.DeleteRoom(roomId)
                    ? Results.Ok(true)
                    : Results.NotFound(new { error = "Room not found." }));
            app.MapPut("/api/rooms/{roomId:guid}", (
                Guid roomId,
                MiniAppApi.UpdateRoomRequest request) =>
            {
                if (request.Title is not { Length: > 0 and <= 4096 }
                    || request.Description is not { Length: > 0 and <= 4096 })
                {
                    return Results.BadRequest(new { error = "Enter valid room details." });
                }

                return ApiTestData.UpdateRoom(
                    roomId,
                    request.Title.Trim(),
                    request.Description.Trim())
                    ? Results.Ok(true)
                    : Results.NotFound(new { error = "Room not found." });
            });
            app.MapGet("/api/rooms/search/{roomId:guid}", (Guid roomId) =>
            {
                var room = ApiTestData.GetRooms().FirstOrDefault(candidate => candidate.Id == roomId);
                return room is null
                    ? Results.NotFound(new { error = "Room not found." })
                    : Results.Ok(new RoomSearchItem(room.Id, room.Title, room.Description,
                        room.ParticipantCount, room.IsAdmin, room.DrawStarted, true));
            });
            app.MapPost("/api/rooms/{roomId:guid}/join", (Guid roomId, MiniAppApi.JoinRoomRequest request) =>
                Results.Ok(new { joined = true }));
            app.MapDelete("/api/rooms/{roomId:guid}/participants/{participantTelegramUserId:long}", (
                Guid roomId,
                long participantTelegramUserId) =>
                ApiTestData.RemoveParticipant(roomId, participantTelegramUserId) switch
                {
                    ApiTestData.RemoveParticipantResult.Removed => Results.Ok(true),
                    ApiTestData.RemoveParticipantResult.NotFound =>
                        Results.NotFound(new { error = "Room or participant not found." }),
                    ApiTestData.RemoveParticipantResult.DrawStarted =>
                        Results.Conflict(new { error = "The draw has already started." }),
                    ApiTestData.RemoveParticipantResult.AdministratorCannotBeRemoved =>
                        Results.BadRequest(new { error = "The room administrator cannot be removed." }),
                    _ => throw new InvalidOperationException("Unexpected participant removal result.")
                });
            app.MapGet("/api/rooms/{roomId:guid}", (Guid roomId) =>
                ApiTestData.GetRoom(roomId) is { } room
                    ? Results.Ok(room)
                    : Results.NotFound(new { error = "Room not found." }));
            app.MapPost("/api/rooms/{roomId:guid}/start-santa", (Guid roomId) =>
                ApiTestData.StartSanta(roomId) switch
                {
                    ApiTestData.StartSantaResult.Started => Results.Ok(true),
                    ApiTestData.StartSantaResult.NotFound =>
                        Results.NotFound(new { error = "Room not found." }),
                    ApiTestData.StartSantaResult.AlreadyStarted =>
                        Results.Conflict(new { error = "The draw has already started." }),
                    ApiTestData.StartSantaResult.NotEnoughParticipants =>
                        Results.BadRequest(new { error = "At least two participants are required." }),
                    ApiTestData.StartSantaResult.NoValidAssignment =>
                        Results.BadRequest(new { error = "No valid draw is possible with these exclusions." }),
                    _ => throw new InvalidOperationException("Unexpected test draw result.")
                });
            app.MapPost("/api/rooms/{roomId:guid}/excluded-pairs", (
                Guid roomId,
                MiniAppApi.ExcludedPairRequest request) =>
                ApiTestData.AddExcludedPair(
                    roomId,
                    request.FirstParticipantId,
                    request.SecondParticipantId)
                    ? Results.Ok(true)
                    : Results.BadRequest(new { error = "The excluded pair could not be added." }));
            app.MapDelete("/api/rooms/{roomId:guid}/excluded-pairs/{firstParticipantId:long}/{secondParticipantId:long}", (
                Guid roomId,
                long firstParticipantId,
                long secondParticipantId) =>
                ApiTestData.RemoveExcludedPair(roomId, firstParticipantId, secondParticipantId)
                    ? Results.Ok(true)
                    : Results.NotFound(new { error = "Excluded pair not found." }));
            app.MapPost("/api/rooms/{roomId:guid}/me/wishes", AddTextWish)
                .DisableAntiforgery();
            app.MapDelete("/api/rooms/{roomId:guid}/me/wishes/{wishIndex:int}", (
                Guid roomId,
                int wishIndex) =>
                ApiTestData.RemoveWish(roomId, wishIndex)
                    ? Results.Ok(true)
                    : Results.NotFound(new { error = "Room or wish not found." }));
        }
    }

    private static async Task<IResult> AddTextWish(
        Guid roomId,
        HttpRequest request,
        CancellationToken cancellationToken)
    {
        var form = await request.ReadFormAsync(cancellationToken);
        var message = form["message"].ToString().Trim();
        if (string.IsNullOrWhiteSpace(message))
        {
            return Results.BadRequest(new { error = "Wish text is required." });
        }

        return ApiTestData.AddWish(roomId, message)
            ? Results.Ok(true)
            : Results.NotFound(new { error = "Room not found." });
    }
}
